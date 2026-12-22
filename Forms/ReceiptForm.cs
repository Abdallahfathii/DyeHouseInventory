
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace DyeHouseInventory.Forms
{
    public partial class ReceiptForm : Form
    {
        private int selectedReceiptId = 0;
        private bool loadingReceipt = false;
        private string loadedReceiptNumber = null;

        public ReceiptForm()
        {
            InitializeComponent();

            SetupDetailsGrid();

            gridDetails.CellValueChanged +=
                gridDetails_CellValueChanged;

            gridDetails.CurrentCellDirtyStateChanged +=
                gridDetails_CurrentCellDirtyStateChanged;

            btnNew.Click += btnNew_Click;
            btnSave.Click += btnSave_Click;
            btnEdit.Click += btnEdit_Click;
            btnDelete.Click += btnDelete_Click;

            cmbWarehouse.SelectedIndexChanged +=
                cmbWarehouse_SelectedIndexChanged;

            txtReceiptNo.Leave += txtReceiptNo_Leave;

            txtDate.Text =
                DateTime.Today.ToString("yyyy-MM-dd");

            gridDetails.DataError += gridDetails_DataError;

            LoadWarehouses();
            LoadSuppliers();
        }

        // يمنع ظهور رسالة خطأ DataGridView الافتراضية (مثلاً لصنف أصبح غير نشط)
        private void gridDetails_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
        }

        private void SetupDetailsGrid()
        {
            gridDetails.Columns.Clear();

            gridDetails.AutoGenerateColumns = false;
            gridDetails.AllowUserToAddRows = true;
            gridDetails.AllowUserToDeleteRows = true;

            DataTable itemsTable = new DataTable();
            itemsTable.Columns.Add("ItemID", typeof(int));
            itemsTable.Columns.Add("ItemName", typeof(string));
            itemsTable.Columns.Add("Unit", typeof(string));

            DataGridViewComboBoxColumn itemColumn =
                new DataGridViewComboBoxColumn();

            itemColumn.Name = "ItemID";
            itemColumn.HeaderText = "الصنف";
            itemColumn.DisplayMember = "ItemName";
            itemColumn.ValueMember = "ItemID";
            itemColumn.DataSource = itemsTable;
            itemColumn.Width = 300;

            DataGridViewTextBoxColumn unitColumn =
                new DataGridViewTextBoxColumn();

            unitColumn.Name = "Unit";
            unitColumn.HeaderText = "الوحدة";
            unitColumn.Width = 100;
            unitColumn.ReadOnly = true;

            DataGridViewTextBoxColumn quantityColumn =
                new DataGridViewTextBoxColumn();

            quantityColumn.Name = "Quantity";
            quantityColumn.HeaderText = "الكمية";
            quantityColumn.Width = 150;

            gridDetails.Columns.Add(itemColumn);
            gridDetails.Columns.Add(unitColumn);
            gridDetails.Columns.Add(quantityColumn);
        }

        private void gridDetails_CurrentCellDirtyStateChanged(
            object sender, EventArgs e)
        {
            if (gridDetails.IsCurrentCellDirty)
            {
                gridDetails.CommitEdit(
                    DataGridViewDataErrorContexts.Commit);
            }
        }

        private void gridDetails_CellValueChanged(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (gridDetails.Columns[e.ColumnIndex].Name == "ItemID")
            {
                UpdateUnitCell(e.RowIndex);
            }
        }

        private void UpdateUnitCell(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= gridDetails.Rows.Count)
                return;

            DataGridViewRow row = gridDetails.Rows[rowIndex];

            object itemValue = row.Cells["ItemID"].Value;

            if (itemValue == null)
            {
                row.Cells["Unit"].Value = "";
                return;
            }

            DataGridViewComboBoxColumn itemColumn =
                (DataGridViewComboBoxColumn)
                gridDetails.Columns["ItemID"];

            DataTable itemsTable =
                itemColumn.DataSource as DataTable;

            if (itemsTable == null)
                return;

            foreach (DataRow item in itemsTable.Rows)
            {
                if (Convert.ToInt32(item["ItemID"]) ==
                    Convert.ToInt32(itemValue))
                {
                    row.Cells["Unit"].Value =
                        item["Unit"].ToString();

                    return;
                }
            }

            row.Cells["Unit"].Value = "";
        }

        private void LoadWarehouses()
        {
            try
            {
                DataTable dt = Db.GetData(
                    @"SELECT WarehouseID, WarehouseName
                      FROM Warehouses
                      WHERE IsActive = 1
                      ORDER BY WarehouseName");

                cmbWarehouse.DataSource = dt;
                cmbWarehouse.DisplayMember = "WarehouseName";
                cmbWarehouse.ValueMember = "WarehouseID";
                cmbWarehouse.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    Util.ErrorMessage(ex, "تحميل", "المخازن"));
            }
        }

        private void LoadSuppliers()
        {
            try
            {
                DataTable dt = Db.GetData(
                    @"SELECT SupplierID, SupplierName
                      FROM Suppliers
                      ORDER BY SupplierName");

                cmbSupplier.DataSource = dt;
                cmbSupplier.DisplayMember = "SupplierName";
                cmbSupplier.ValueMember = "SupplierID";
                cmbSupplier.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    Util.ErrorMessage(ex, "تحميل", "الموردين"));
            }
        }


        private void LoadItemsForWarehouse()
        {
            if (cmbWarehouse.SelectedValue == null ||
                cmbWarehouse.SelectedValue is DataRowView)
                return;

            try
            {
                int warehouseId;

                if (!int.TryParse(
                    cmbWarehouse.SelectedValue.ToString(),
                    out warehouseId))
                    return;

                DataTable dt = Db.GetData(
                    @"SELECT ItemID, ItemName, Unit
              FROM Items
              WHERE WarehouseID = @id
              AND IsActive = 1
              ORDER BY ItemName",
                    new SqlParameter("@id", warehouseId));

                DataGridViewComboBoxColumn column =
                    (DataGridViewComboBoxColumn)
                    gridDetails.Columns["ItemID"];

                column.DataSource = dt;
                column.DisplayMember = "ItemName";
                column.ValueMember = "ItemID";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    Util.ErrorMessage(ex, "تحميل", "الأصناف"));
            }
        }



        private void cmbWarehouse_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            if (loadingReceipt)
                return;

            // امسح الصفوف القديمة أولاً
            gridDetails.Rows.Clear();

            // بعد ذلك حمّل أصناف المخزن الجديد
            LoadItemsForWarehouse();
        }


        private bool ValidateReceipt()
        {
            if (string.IsNullOrWhiteSpace(txtReceiptNo.Text))
            {
                MessageBox.Show("اكتب رقم إذن الوارد.");
                txtReceiptNo.Focus();
                return false;
            }

            DateTime receiptDate;

            if (!Util.TryParseDate(txtDate.Text, out receiptDate))
            {
                MessageBox.Show("اكتب التاريخ بالشكل yyyy-MM-dd مثال 2026-12-16.");
                txtDate.Focus();
                return false;
            }

            if (cmbWarehouse.SelectedValue == null ||
                cmbWarehouse.SelectedValue is DataRowView)
            {
                MessageBox.Show("اختار المخزن.");
                return false;
            }

            gridDetails.EndEdit();

            int validRows = 0;

            foreach (DataGridViewRow row in gridDetails.Rows)
            {
                if (row.IsNewRow)
                    continue;

                if (row.Cells["ItemID"].Value == null)
                {
                    MessageBox.Show(
                        "اختار الصنف في كل سطر.");
                    return false;
                }

                decimal quantity;

                if (!Util.TryParseDecimal(
                    row.Cells["Quantity"].Value,
                    out quantity) || quantity <= 0)
                {
                    MessageBox.Show(
                        "اكتب كمية صحيحة أكبر من صفر.");
                    return false;
                }

                validRows++;
            }

            if (validRows == 0)
            {
                MessageBox.Show(
                    "أضف صنفًا واحدًا على الأقل.");
                return false;
            }

            return true;
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateReceipt())
                return;

            using (SqlConnection con = Db.GetConnection())
            {
                SqlTransaction transaction = null;

                try
                {
                    con.Open();
                    transaction = con.BeginTransaction(IsolationLevel.Serializable);

                    using (SqlCommand dup = new SqlCommand(
                        "SELECT COUNT(*) FROM ReceiptHeaders WHERE ReceiptNumber = @n",
                        con, transaction))
                    {
                        dup.Parameters.AddWithValue("@n", txtReceiptNo.Text.Trim());

                        if (Convert.ToInt32(dup.ExecuteScalar()) > 0)
                        {
                            transaction.Rollback();
                            MessageBox.Show("رقم الإذن مستخدم بالفعل. اكتب رقمًا جديدًا أو حمّل الإذن ثم اضغط تعديل.");
                            return;
                        }
                    }

                    string headerQuery = @"
                        INSERT INTO ReceiptHeaders
                        (ReceiptNumber, ReceiptDate, WarehouseID,
                         SupplierID, Notes)
                        VALUES
                        (@number, @date, @warehouse, @supplier, @notes);

                        SELECT CAST(SCOPE_IDENTITY() AS INT);";

                    int receiptId;

                    using (SqlCommand cmd = new SqlCommand(
                        headerQuery, con, transaction))
                    {
                        cmd.Parameters.AddWithValue(
                            "@number", txtReceiptNo.Text.Trim());

                        cmd.Parameters.AddWithValue(
                            "@date", ParseDateOrToday());

                        cmd.Parameters.AddWithValue(
                            "@warehouse",
                            cmbWarehouse.SelectedValue);

                        cmd.Parameters.AddWithValue(
                            "@supplier",
                            cmbSupplier.SelectedIndex == -1
                                ? (object)DBNull.Value
                                : cmbSupplier.SelectedValue);

                        cmd.Parameters.AddWithValue(
                            "@notes",
                            string.IsNullOrWhiteSpace(txtNotes.Text)
                                ? (object)DBNull.Value
                                : txtNotes.Text.Trim());

                        receiptId = Convert.ToInt32(
                            cmd.ExecuteScalar());
                    }

                    foreach (DataGridViewRow row in gridDetails.Rows)
                    {
                        if (row.IsNewRow)
                            continue;

                        using (SqlCommand cmd = new SqlCommand(
                            @"INSERT INTO ReceiptDetails
                              (ReceiptID, ItemID, Quantity)
                              VALUES (@receipt, @item, @quantity)",
                            con, transaction))
                        {
                            cmd.Parameters.AddWithValue(
                                "@receipt", receiptId);

                            cmd.Parameters.AddWithValue(
                                "@item", row.Cells["ItemID"].Value);

                            cmd.Parameters.AddWithValue(
                                "@quantity",
                                ParseQuantity(row));

                            cmd.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();

                    MessageBox.Show(
                        "تم حفظ إذن الوارد بنجاح.");

                    ClearFields();
                }
                catch (Exception ex)
                {
                    if (transaction != null)
                        transaction.Rollback();

                    MessageBox.Show(
                        Util.ErrorMessage(ex, "حفظ", "إذن الوارد"));
                }
            }
        }

        private void txtReceiptNo_Leave(
            object sender, EventArgs e)
        {
            string number = txtReceiptNo.Text.Trim();

            if (number.Length == 0)
                return;

            // نفس الإذن المحمّل بالفعل: لا نعيد تحميله حتى لا نضيّع تعديلات المستخدم
            if (selectedReceiptId != 0 && number == loadedReceiptNumber)
                return;

            LoadReceipt(number);
        }

        private void LoadReceipt(string receiptNumber)
        {
            try
            {
                DataTable header = Db.GetData(
                    @"SELECT *
                      FROM ReceiptHeaders
                      WHERE ReceiptNumber = @number",
                    new SqlParameter("@number", receiptNumber));

                if (header.Rows.Count == 0)
                {
                    // رقم جديد: لازم ننسى أي إذن كان محمّلاً قبل كده
                    // وإلا زر تعديل هيكتب فوق الإذن القديم
                    selectedReceiptId = 0;
                    loadedReceiptNumber = null;
                    return;
                }

                loadingReceipt = true;

                DataRow h = header.Rows[0];

                selectedReceiptId =
                    Convert.ToInt32(h["ReceiptID"]);

                loadedReceiptNumber = receiptNumber;

                txtDate.Text =
                    Convert.ToDateTime(h["ReceiptDate"])
                    .ToString("yyyy-MM-dd");



                cmbWarehouse.SelectedValue =
                    Convert.ToInt32(h["WarehouseID"]);

                // امسح الصفوف قبل تغيير مصدر الأصناف
                gridDetails.Rows.Clear();

                LoadItemsForWarehouse();



                if (h["SupplierID"] == DBNull.Value)
                {
                    cmbSupplier.SelectedIndex = -1;
                }
                else
                {
                    cmbSupplier.SelectedValue =
                        Convert.ToInt32(h["SupplierID"]);
                }

                txtNotes.Text =
                    h["Notes"] == DBNull.Value
                    ? "" : h["Notes"].ToString();

                gridDetails.Rows.Clear();

                DataTable details = Db.GetData(
                    @"SELECT ItemID, Quantity
                      FROM ReceiptDetails
                      WHERE ReceiptID = @id",
                    new SqlParameter("@id", selectedReceiptId));

                foreach (DataRow row in details.Rows)
                {
                    int index = gridDetails.Rows.Add();

                    gridDetails.Rows[index].Cells["ItemID"].Value =
                        Convert.ToInt32(row["ItemID"]);

                    UpdateUnitCell(index);

                    gridDetails.Rows[index].Cells["Quantity"].Value =
                        Util.FormatQty(row["Quantity"]);
                }

                loadingReceipt = false;
            }
            catch (Exception ex)
            {
                loadingReceipt = false;

                MessageBox.Show(
                    Util.ErrorMessage(ex, "تحميل", "إذن الوارد"));
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (selectedReceiptId == 0)
            {
                MessageBox.Show(
                    "اكتب رقم إذن موجودًا في خانة رقم الإذن أولاً.");
                return;
            }

            if (!ValidateReceipt())
                return;

            using (SqlConnection con = Db.GetConnection())
            {
                SqlTransaction transaction = null;

                try
                {
                    con.Open();
                    transaction = con.BeginTransaction(IsolationLevel.Serializable);

                    if (!CheckStockAfterReceiptChange(
                        con, transaction, selectedReceiptId,
                        Convert.ToInt32(cmbWarehouse.SelectedValue),
                        ReadGridQuantities()))
                    {
                        transaction.Rollback();
                        return;
                    }

                    using (SqlCommand cmd = new SqlCommand(
                        @"UPDATE ReceiptHeaders
                          SET ReceiptDate = @date,
                              WarehouseID = @warehouse,
                              SupplierID = @supplier,
                              Notes = @notes
                          WHERE ReceiptID = @id",
                        con, transaction))
                    {
                        cmd.Parameters.AddWithValue(
                            "@date", ParseDateOrToday());

                        cmd.Parameters.AddWithValue(
                            "@warehouse",
                            cmbWarehouse.SelectedValue);

                        cmd.Parameters.AddWithValue(
                            "@supplier",
                            cmbSupplier.SelectedIndex == -1
                                ? (object)DBNull.Value
                                : cmbSupplier.SelectedValue);

                        cmd.Parameters.AddWithValue(
                            "@notes",
                            string.IsNullOrWhiteSpace(txtNotes.Text)
                                ? (object)DBNull.Value
                                : txtNotes.Text.Trim());

                        cmd.Parameters.AddWithValue(
                            "@id", selectedReceiptId);

                        cmd.ExecuteNonQuery();
                    }

                    using (SqlCommand cmd = new SqlCommand(
                        "DELETE FROM ReceiptDetails WHERE ReceiptID = @id",
                        con, transaction))
                    {
                        cmd.Parameters.AddWithValue(
                            "@id", selectedReceiptId);

                        cmd.ExecuteNonQuery();
                    }

                    foreach (DataGridViewRow row in gridDetails.Rows)
                    {
                        if (row.IsNewRow)
                            continue;

                        using (SqlCommand cmd = new SqlCommand(
                            @"INSERT INTO ReceiptDetails
                              (ReceiptID, ItemID, Quantity)
                              VALUES (@receipt, @item, @quantity)",
                            con, transaction))
                        {
                            cmd.Parameters.AddWithValue(
                                "@receipt", selectedReceiptId);

                            cmd.Parameters.AddWithValue(
                                "@item", row.Cells["ItemID"].Value);

                            cmd.Parameters.AddWithValue(
                                "@quantity",
                                ParseQuantity(row));

                            cmd.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();

                    MessageBox.Show(
                        "تم تعديل إذن الوارد بنجاح.");

                    ClearFields();
                }
                catch (Exception ex)
                {
                    if (transaction != null)
                        transaction.Rollback();

                    MessageBox.Show(
                        Util.ErrorMessage(ex, "تعديل", "إذن الوارد"));
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedReceiptId == 0)
            {
                MessageBox.Show(
                    "حمّل إذن الوارد أولاً عن طريق رقم الإذن.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "هل أنت متأكد من حذف إذن الوارد؟",
                "تأكيد الحذف",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            using (SqlConnection con = Db.GetConnection())
            {
                SqlTransaction transaction = null;

                try
                {
                    con.Open();
                    transaction = con.BeginTransaction(IsolationLevel.Serializable);

                    if (!CheckStockAfterReceiptChange(
                        con, transaction, selectedReceiptId, 0,
                        new Dictionary<int, decimal>()))
                    {
                        transaction.Rollback();
                        return;
                    }

                    using (SqlCommand cmd = new SqlCommand(
                        "DELETE FROM ReceiptDetails WHERE ReceiptID = @id",
                        con, transaction))
                    {
                        cmd.Parameters.AddWithValue(
                            "@id", selectedReceiptId);

                        cmd.ExecuteNonQuery();
                    }

                    using (SqlCommand cmd = new SqlCommand(
                        "DELETE FROM ReceiptHeaders WHERE ReceiptID = @id",
                        con, transaction))
                    {
                        cmd.Parameters.AddWithValue(
                            "@id", selectedReceiptId);

                        cmd.ExecuteNonQuery();
                    }

                    transaction.Commit();

                    MessageBox.Show(
                        "تم حذف إذن الوارد بنجاح.");

                    ClearFields();
                }
                catch (Exception ex)
                {
                    if (transaction != null)
                        transaction.Rollback();

                    MessageBox.Show(
                        Util.ErrorMessage(ex, "حذف", "إذن الوارد"));
                }
            }
        }

        private DateTime ParseDateOrToday()
        {
            DateTime d;
            return Util.TryParseDate(txtDate.Text, out d) ? d : DateTime.Today;
        }

        private static decimal ParseQuantity(DataGridViewRow row)
        {
            decimal q;
            Util.TryParseDecimal(row.Cells["Quantity"].Value, out q);
            return q;
        }

        // إجمالي الكميات لكل صنف في الشبكة (لو الصنف تكرر بنجمعه)
        private Dictionary<int, decimal> ReadGridQuantities()
        {
            Dictionary<int, decimal> result = new Dictionary<int, decimal>();

            foreach (DataGridViewRow row in gridDetails.Rows)
            {
                if (row.IsNewRow || row.Cells["ItemID"].Value == null)
                    continue;

                int itemId = Convert.ToInt32(row.Cells["ItemID"].Value);
                decimal q = ParseQuantity(row);

                if (result.ContainsKey(itemId)) result[itemId] += q;
                else result[itemId] = q;
            }

            return result;
        }

        // يتأكد إن تعديل/حذف الإذن مش هيخلي رصيد أي صنف بالسالب
        private bool CheckStockAfterReceiptChange(
            SqlConnection con,
            SqlTransaction tx,
            int receiptId,
            int newWarehouseId,
            Dictionary<int, decimal> newQuantities)
        {
            // (مخزن، صنف) المتأثرين: القديم المسجل + الجديد من الشبكة
            HashSet<string> keys = new HashSet<string>();

            using (SqlCommand cmd = new SqlCommand(
                @"SELECT H.WarehouseID, D.ItemID
                  FROM ReceiptHeaders H
                  INNER JOIN ReceiptDetails D ON D.ReceiptID = H.ReceiptID
                  WHERE H.ReceiptID = @r", con, tx))
            {
                cmd.Parameters.AddWithValue("@r", receiptId);

                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                        keys.Add(rd.GetInt32(0) + "|" + rd.GetInt32(1));
                }
            }

            foreach (KeyValuePair<int, decimal> kv in newQuantities)
                keys.Add(newWarehouseId + "|" + kv.Key);

            foreach (string key in keys)
            {
                string[] parts = key.Split('|');
                int warehouseId = int.Parse(parts[0]);
                int itemId = int.Parse(parts[1]);

                decimal balance;

                using (SqlCommand cmd = new SqlCommand(
                    @"SELECT
                        COALESCE((SELECT SUM(D.Quantity)
                                  FROM ReceiptHeaders H
                                  INNER JOIN ReceiptDetails D ON D.ReceiptID = H.ReceiptID
                                  WHERE H.WarehouseID = @w AND D.ItemID = @i
                                  AND H.ReceiptID <> @r), 0)
                        -
                        COALESCE((SELECT SUM(D.Quantity)
                                  FROM IssueHeaders H
                                  INNER JOIN IssueDetails D ON D.IssueID = H.IssueID
                                  WHERE H.WarehouseID = @w AND D.ItemID = @i), 0)",
                    con, tx))
                {
                    cmd.Parameters.AddWithValue("@w", warehouseId);
                    cmd.Parameters.AddWithValue("@i", itemId);
                    cmd.Parameters.AddWithValue("@r", receiptId);
                    balance = Convert.ToDecimal(cmd.ExecuteScalar());
                }

                decimal added;
                if (warehouseId == newWarehouseId &&
                    newQuantities.TryGetValue(itemId, out added))
                    balance += added;

                if (balance < 0)
                {
                    MessageBox.Show(
                        "لا يمكن تنفيذ العملية لأن الرصيد سيصبح بالسالب (" + balance +
                        ") لأحد الأصناف بسبب أذون صرف مسجلة عليه.\nعدّل أذون الصرف أولاً.");
                    return false;
                }
            }

            return true;
        }

        private void ClearFields()
        {
            loadingReceipt = true;

            selectedReceiptId = 0;
            loadedReceiptNumber = null;

            txtReceiptNo.Clear();
            txtDate.Text =
                DateTime.Today.ToString("yyyy-MM-dd");

            txtNotes.Clear();

            cmbWarehouse.SelectedIndex = -1;
            cmbSupplier.SelectedIndex = -1;

            gridDetails.Rows.Clear();

            loadingReceipt = false;

            txtReceiptNo.Focus();
        }

        private void btnPrint_Click_1(object sender, EventArgs e)
        {
            if (selectedReceiptId == 0)
            {
                MessageBox.Show(
                    "من فضلك حمّل إذن التوريد أولاً عن طريق رقم الإذن.");
                return;
            }

            string reportPath =
                System.IO.Path.Combine(
                    Application.StartupPath,
                    "Reports",
                    "ReceiptReport.rpt");

            if (!System.IO.File.Exists(reportPath))
            {
                MessageBox.Show(
                    "ملف Reports\\ReceiptReport.rpt غير موجود.");
                return;
            }

            try
            {
                using (ReportViewerForm viewer =
                    new ReportViewerForm(reportPath, selectedReceiptId))
                {
                    viewer.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(Util.ErrorMessage(ex, "فتح", "تقرير إذن الوارد"));
            }
        }
    }
}
