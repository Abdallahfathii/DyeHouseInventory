
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace DyeHouseInventory.Forms
{
    public partial class IssueForm : Form
    {
        private bool isLoading = false;
        private int currentIssueId = 0;
        private string loadedIssueNumber = null;

        private class IssueLine
        {
            public int ItemID;
            public decimal Quantity;
        }

        public IssueForm()
        {
            InitializeComponent();

            SetupDetailsGrid();

            gridDetails.CellValueChanged +=
                gridDetails_CellValueChanged;

            gridDetails.CurrentCellDirtyStateChanged +=
                gridDetails_CurrentCellDirtyStateChanged;

            cmbWarehouse.SelectedIndexChanged +=
                cmbWarehouse_SelectedIndexChanged;

            btnNew.Click += btnNew_Click;
            btnSave.Click += btnSave_Click;
            btnEdit.Click += btnEdit_Click;
            btnDelete.Click += btnDelete_Click;
            btnPrint.Click += btnPrint_Click;

            txtIssueNo.Leave += txtIssueNo_Leave;

            gridDetails.DataError += gridDetails_DataError;
        }

        private void gridDetails_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
        }

        private void IssueForm_Load(object sender, EventArgs e)
        {
            txtDate.Text = DateTime.Now.ToString("yyyy-MM-dd");

            LoadWarehouses();
            LoadCustomers();
        }

        private void SetupDetailsGrid()
        {
            gridDetails.Columns.Clear();

            gridDetails.AutoGenerateColumns = false;
            gridDetails.AllowUserToAddRows = true;
            gridDetails.AllowUserToDeleteRows = true;

            DataTable dt = new DataTable();
            dt.Columns.Add("ItemID", typeof(int));
            dt.Columns.Add("ItemName", typeof(string));
            dt.Columns.Add("Unit", typeof(string));

            DataGridViewComboBoxColumn itemColumn =
                new DataGridViewComboBoxColumn();

            itemColumn.Name = "ItemID";
            itemColumn.HeaderText = "الصنف";
            itemColumn.DisplayMember = "ItemName";
            itemColumn.ValueMember = "ItemID";
            itemColumn.DataSource = dt;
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

        private void LoadCustomers()
        {
            try
            {
                DataTable dt = Db.GetData(
                    @"SELECT CustomerID, CustomerName
                      FROM Customers
                      ORDER BY CustomerName");

                cmbDepartment.DataSource = dt;
                cmbDepartment.DisplayMember = "CustomerName";
                cmbDepartment.ValueMember = "CustomerID";
                cmbDepartment.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    Util.ErrorMessage(ex, "تحميل", "العملاء"));
            }
        }

        private void cmbWarehouse_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            if (isLoading)
                return;

            if (cmbWarehouse.SelectedValue == null ||
                cmbWarehouse.SelectedValue is DataRowView)
                return;

            gridDetails.Rows.Clear();
            LoadItemsForWarehouse();
        }

        private void LoadItemsForWarehouse()
        {
            if (cmbWarehouse.SelectedValue == null ||
                cmbWarehouse.SelectedValue is DataRowView)
                return;

            int warehouseId;

            if (!int.TryParse(
                cmbWarehouse.SelectedValue.ToString(),
                out warehouseId))
                return;

            try
            {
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
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    Util.ErrorMessage(ex, "تحميل", "الأصناف"));
            }
        }

        private bool ValidateHeader(
            out DateTime issueDate,
            out int warehouseId,
            out int customerId)
        {
            issueDate = DateTime.MinValue;
            warehouseId = 0;
            customerId = 0;

            if (string.IsNullOrWhiteSpace(txtIssueNo.Text))
            {
                MessageBox.Show("أدخل رقم إذن الصرف.");
                return false;
            }

            if (!Util.TryParseDate(txtDate.Text, out issueDate))
            {
                MessageBox.Show("اكتب التاريخ بالشكل yyyy-MM-dd مثال 2026-12-16.");
                return false;
            }

            if (cmbWarehouse.SelectedValue == null ||
                !int.TryParse(
                    cmbWarehouse.SelectedValue.ToString(),
                    out warehouseId))
            {
                MessageBox.Show("اختر المخزن.");
                return false;
            }

            if (cmbDepartment.SelectedValue == null ||
                !int.TryParse(
                    cmbDepartment.SelectedValue.ToString(),
                    out customerId))
            {
                MessageBox.Show("اختر العميل.");
                return false;
            }

            return true;
        }

        private bool ReadLines(out List<IssueLine> lines)
        {
            lines = new List<IssueLine>();

            gridDetails.EndEdit();

            foreach (DataGridViewRow row in gridDetails.Rows)
            {
                if (row.IsNewRow)
                    continue;

                if (row.Cells["ItemID"].Value == null ||
                    row.Cells["Quantity"].Value == null)
                {
                    MessageBox.Show("أكمل الصنف والكمية.");
                    return false;
                }

                int itemId;
                decimal quantity;

                if (!int.TryParse(
                    row.Cells["ItemID"].Value.ToString(),
                    out itemId))
                {
                    MessageBox.Show("اختر صنفًا صحيحًا.");
                    return false;
                }

                if (!Util.TryParseDecimal(
                    row.Cells["Quantity"].Value,
                    out quantity) || quantity <= 0)
                {
                    MessageBox.Show(
                        "أدخل كمية صحيحة أكبر من صفر.");
                    return false;
                }

                lines.Add(new IssueLine
                {
                    ItemID = itemId,
                    Quantity = quantity
                });
            }

            if (lines.Count == 0)
            {
                MessageBox.Show(
                    "أضف صنفًا واحدًا على الأقل.");
                return false;
            }

            return true;
        }

        private decimal GetAvailableStock(
            SqlConnection con,
            SqlTransaction transaction,
            int warehouseId,
            int itemId,
            int excludeIssueId)
        {
            string sql = @"
                SELECT
                    COALESCE((
                        SELECT SUM(D.Quantity)
                        FROM ReceiptHeaders H
                        INNER JOIN ReceiptDetails D
                            ON D.ReceiptID = H.ReceiptID
                        WHERE H.WarehouseID = @warehouse
                        AND D.ItemID = @item
                    ), 0)
                    -
                    COALESCE((
                        SELECT SUM(D.Quantity)
                        FROM IssueHeaders H
                        INNER JOIN IssueDetails D
                            ON D.IssueID = H.IssueID
                        WHERE H.WarehouseID = @warehouse
                        AND D.ItemID = @item
                        AND H.IssueID <> @exclude
                    ), 0)";

            using (SqlCommand cmd =
                new SqlCommand(sql, con, transaction))
            {
                cmd.Parameters.AddWithValue(
                    "@warehouse", warehouseId);

                cmd.Parameters.AddWithValue("@item", itemId);

                cmd.Parameters.AddWithValue(
                    "@exclude", excludeIssueId);

                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }

        private bool CheckStock(
            SqlConnection con,
            SqlTransaction transaction,
            int warehouseId,
            List<IssueLine> lines,
            int excludeIssueId)
        {
            Dictionary<int, decimal> totals =
                new Dictionary<int, decimal>();

            foreach (IssueLine line in lines)
            {
                if (!totals.ContainsKey(line.ItemID))
                    totals[line.ItemID] = 0;

                totals[line.ItemID] += line.Quantity;
            }

            foreach (KeyValuePair<int, decimal> item in totals)
            {
                decimal available = GetAvailableStock(
                    con,
                    transaction,
                    warehouseId,
                    item.Key,
                    excludeIssueId);

                if (item.Value > available)
                {
                    MessageBox.Show(
                        "الكمية المطلوبة أكبر من الرصيد المتاح.\n" +
                        "الرصيد المتاح: " + available +
                        "\nالكمية المطلوبة: " + item.Value);

                    return false;
                }
            }

            return true;
        }

        private void InsertDetails(
            SqlConnection con,
            SqlTransaction transaction,
            int issueId,
            List<IssueLine> lines)
        {
            foreach (IssueLine line in lines)
            {
                using (SqlCommand cmd = new SqlCommand(
                    @"INSERT INTO IssueDetails
                      (IssueID, ItemID, Quantity)
                      VALUES (@issue, @item, @quantity)",
                    con, transaction))
                {
                    cmd.Parameters.AddWithValue(
                        "@issue", issueId);

                    cmd.Parameters.AddWithValue(
                        "@item", line.ItemID);

                    cmd.Parameters.AddWithValue(
                        "@quantity", line.Quantity);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            DateTime issueDate;
            int warehouseId, customerId;

            if (!ValidateHeader(
                out issueDate, out warehouseId, out customerId))
                return;

            List<IssueLine> lines;

            if (!ReadLines(out lines))
                return;

            try
            {
                using (SqlConnection con = Db.GetConnection())
                {
                    con.Open();

                    using (SqlTransaction transaction =
                        con.BeginTransaction(IsolationLevel.Serializable))
                    {
                        try
                        {
                            if (!CheckStock(
                                con, transaction,
                                warehouseId, lines, 0))
                            {
                                transaction.Rollback();
                                return;
                            }

                            using (SqlCommand dup = new SqlCommand(
                                "SELECT COUNT(*) FROM IssueHeaders WHERE IssueNumber = @n",
                                con, transaction))
                            {
                                dup.Parameters.AddWithValue("@n", txtIssueNo.Text.Trim());

                                if (Convert.ToInt32(dup.ExecuteScalar()) > 0)
                                {
                                    transaction.Rollback();
                                    MessageBox.Show("رقم الإذن مستخدم بالفعل. اكتب رقمًا جديدًا أو حمّل الإذن ثم اضغط تعديل.");
                                    return;
                                }
                            }

                            string sql = @"
                                INSERT INTO IssueHeaders
                                (IssueNumber, IssueDate, WarehouseID,
                                 CustomerID, Notes)
                                OUTPUT INSERTED.IssueID
                                VALUES
                                (@number, @date, @warehouse,
                                 @customer, @notes)";

                            int issueId;

                            using (SqlCommand cmd =
                                new SqlCommand(sql, con, transaction))
                            {
                                cmd.Parameters.AddWithValue(
                                    "@number",
                                    txtIssueNo.Text.Trim());

                                cmd.Parameters.AddWithValue(
                                    "@date", issueDate);

                                cmd.Parameters.AddWithValue(
                                    "@warehouse", warehouseId);

                                cmd.Parameters.AddWithValue(
                                    "@customer", customerId);

                                cmd.Parameters.AddWithValue(
                                    "@notes",
                                    string.IsNullOrWhiteSpace(txtNotes.Text)
                                        ? (object)DBNull.Value
                                        : txtNotes.Text.Trim());

                                issueId = Convert.ToInt32(
                                    cmd.ExecuteScalar());
                            }

                            InsertDetails(
                                con, transaction, issueId, lines);

                            transaction.Commit();

                            currentIssueId = issueId;
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }

                MessageBox.Show(
                    "تم حفظ إذن الصرف بنجاح.");

                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    Util.ErrorMessage(ex, "حفظ", "إذن الصرف"));
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (currentIssueId == 0)
            {
                MessageBox.Show(
                    "ابحث عن إذن الصرف أولاً.");
                return;
            }

            DateTime issueDate;
            int warehouseId, customerId;

            if (!ValidateHeader(
                out issueDate, out warehouseId, out customerId))
                return;

            List<IssueLine> lines;

            if (!ReadLines(out lines))
                return;

            try
            {
                using (SqlConnection con = Db.GetConnection())
                {
                    con.Open();

                    using (SqlTransaction transaction =
                        con.BeginTransaction(IsolationLevel.Serializable))
                    {
                        try
                        {
                            if (!CheckStock(
                                con, transaction,
                                warehouseId, lines, currentIssueId))
                            {
                                transaction.Rollback();
                                return;
                            }

                            using (SqlCommand cmd = new SqlCommand(
                                @"UPDATE IssueHeaders
                                  SET IssueNumber = @number,
                                      IssueDate = @date,
                                      WarehouseID = @warehouse,
                                      CustomerID = @customer,
                                      Notes = @notes
                                  WHERE IssueID = @id",
                                con, transaction))
                            {
                                cmd.Parameters.AddWithValue(
                                    "@number",
                                    txtIssueNo.Text.Trim());

                                cmd.Parameters.AddWithValue(
                                    "@date", issueDate);

                                cmd.Parameters.AddWithValue(
                                    "@warehouse", warehouseId);

                                cmd.Parameters.AddWithValue(
                                    "@customer", customerId);

                                cmd.Parameters.AddWithValue(
                                    "@notes",
                                    string.IsNullOrWhiteSpace(txtNotes.Text)
                                        ? (object)DBNull.Value
                                        : txtNotes.Text.Trim());

                                cmd.Parameters.AddWithValue(
                                    "@id", currentIssueId);

                                cmd.ExecuteNonQuery();
                            }

                            using (SqlCommand cmd = new SqlCommand(
                                "DELETE FROM IssueDetails WHERE IssueID = @id",
                                con, transaction))
                            {
                                cmd.Parameters.AddWithValue(
                                    "@id", currentIssueId);

                                cmd.ExecuteNonQuery();
                            }

                            InsertDetails(
                                con, transaction,
                                currentIssueId, lines);

                            transaction.Commit();
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }

                MessageBox.Show(
                    "تم تعديل إذن الصرف بنجاح.");

                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    Util.ErrorMessage(ex, "تعديل", "إذن الصرف"));
            }
        }

        private void txtIssueNo_Leave(
            object sender, EventArgs e)
        {
            string number = txtIssueNo.Text.Trim();

            if (number.Length == 0)
                return;

            if (currentIssueId != 0 && number == loadedIssueNumber)
                return;

            LoadIssue(number);
        }

        private void LoadIssue(string issueNumber)
        {
            try
            {
                DataTable header = Db.GetData(
                    @"SELECT *
                      FROM IssueHeaders
                      WHERE IssueNumber = @number",
                    new SqlParameter("@number", issueNumber));

                if (header.Rows.Count == 0)
                {
                    // رقم جديد: انسَ الإذن المحمّل سابقاً
                    currentIssueId = 0;
                    loadedIssueNumber = null;
                    return;
                }

                DataRow h = header.Rows[0];

                isLoading = true;

                currentIssueId =
                    Convert.ToInt32(h["IssueID"]);

                loadedIssueNumber = issueNumber;

                txtIssueNo.Text =
                    h["IssueNumber"].ToString();

                txtDate.Text =
                    Convert.ToDateTime(h["IssueDate"])
                    .ToString("yyyy-MM-dd");

                txtNotes.Text =
                    h["Notes"] == DBNull.Value
                    ? "" : h["Notes"].ToString();

                cmbWarehouse.SelectedValue =
                    Convert.ToInt32(h["WarehouseID"]);

                if (h["CustomerID"] != DBNull.Value)
                {
                    cmbDepartment.SelectedValue =
                        Convert.ToInt32(h["CustomerID"]);
                }
                else
                {
                    cmbDepartment.SelectedIndex = -1;
                }

                isLoading = false;

                gridDetails.Rows.Clear();
                LoadItemsForWarehouse();

                DataTable details = Db.GetData(
                    @"SELECT ItemID, Quantity
                      FROM IssueDetails
                      WHERE IssueID = @id",
                    new SqlParameter("@id", currentIssueId));

                foreach (DataRow row in details.Rows)
                {
                    int index = gridDetails.Rows.Add();

                    gridDetails.Rows[index].Cells["ItemID"].Value =
                        Convert.ToInt32(row["ItemID"]);

                    UpdateUnitCell(index);

                    gridDetails.Rows[index].Cells["Quantity"].Value =
                        Util.FormatQty(row["Quantity"]);
                }
            }
            catch (Exception ex)
            {
                isLoading = false;

                MessageBox.Show(
                    Util.ErrorMessage(ex, "تحميل", "إذن الصرف"));
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (currentIssueId == 0)
            {
                MessageBox.Show(
                    "ابحث عن إذن الصرف أولاً.");
                return;
            }

            if (MessageBox.Show(
                "هل تريد حذف إذن الصرف؟",
                "تأكيد الحذف",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection con = Db.GetConnection())
                {
                    con.Open();

                    using (SqlTransaction transaction =
                        con.BeginTransaction(IsolationLevel.Serializable))
                    {
                        try
                        {
                            using (SqlCommand cmd = new SqlCommand(
                                "DELETE FROM IssueDetails WHERE IssueID = @id",
                                con, transaction))
                            {
                                cmd.Parameters.AddWithValue(
                                    "@id", currentIssueId);

                                cmd.ExecuteNonQuery();
                            }

                            using (SqlCommand cmd = new SqlCommand(
                                "DELETE FROM IssueHeaders WHERE IssueID = @id",
                                con, transaction))
                            {
                                cmd.Parameters.AddWithValue(
                                    "@id", currentIssueId);

                                cmd.ExecuteNonQuery();
                            }

                            transaction.Commit();
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }

                MessageBox.Show("تم حذف إذن الصرف.");
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    Util.ErrorMessage(ex, "حذف", "إذن الصرف"));
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (currentIssueId == 0)
            {
                MessageBox.Show(
                    "من فضلك حمّل إذن الصرف أولاً عن طريق رقم الإذن.");
                return;
            }

            string reportPath =
                System.IO.Path.Combine(
                    Application.StartupPath,
                    "Reports",
                    "IssueReport.rpt");

            if (!System.IO.File.Exists(reportPath))
            {
                MessageBox.Show(
                    "ملف Reports\\IssueReport.rpt غير موجود.");
                return;
            }

            try
            {
                using (ReportViewerForm viewer = new ReportViewerForm(
                    reportPath,
                    "{vw_IssueReport.IssueID} = " + currentIssueId))
                {
                    viewer.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(Util.ErrorMessage(ex, "فتح", "تقرير إذن الصرف"));
            }
        }

        private void ClearForm()
        {
            isLoading = true;

            currentIssueId = 0;
            loadedIssueNumber = null;

            txtIssueNo.Clear();
            txtDate.Text =
                DateTime.Now.ToString("yyyy-MM-dd");

            txtNotes.Clear();

            cmbWarehouse.SelectedIndex = -1;
            cmbDepartment.SelectedIndex = -1;

            gridDetails.Rows.Clear();

            isLoading = false;
        }
    }
}
