
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace DyeHouseInventory.Forms
{
    public partial class ItemsForm : Form
    {
        private int selectedItemId = 0;

        public ItemsForm()
        {
            InitializeComponent();

            // Unit options
            cmbUnit.Items.Clear();
            cmbUnit.Items.Add("KG");
            cmbUnit.Items.Add("Meter");
            cmbUnit.DropDownStyle = ComboBoxStyle.DropDownList;

            // Events
            btnNew.Click += btnNew_Click;
            btnSave.Click += btnSave_Click;
            btnEdit.Click += btnEdit_Click;
            btnDelete.Click += btnDelete_Click;
            gridDetails.AllowUserToAddRows = false;
            gridDetails.CellClick += gridDetails_CellClick;
        }

        // Load warehouses into ComboBox
        private void LoadWarehouses()
        {
            try
            {
                DataTable dt = Db.GetData(
                    "SELECT WarehouseID, WarehouseName FROM Warehouses ORDER BY WarehouseName");

                cmbWarehouse.DataSource = dt;
                cmbWarehouse.DisplayMember = "WarehouseName";
                cmbWarehouse.ValueMember = "WarehouseID";
                cmbWarehouse.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(Util.ErrorMessage(ex, "تحميل", "المخازن"));
            }
        }

        // Load items into DataGridView
        private void LoadItems()
        {
            try
            {
                gridDetails.DataSource = Db.GetData(
                    @"SELECT
                I.ItemID,
                I.ItemCode,
                I.ItemName,
                I.Unit,
                I.WarehouseID,
                W.WarehouseName
              FROM Items I
              INNER JOIN Warehouses W
                ON I.WarehouseID = W.WarehouseID
              ORDER BY I.ItemID");

                // إخفاء الأعمدة الداخلية
                if (gridDetails.Columns["ItemID"] != null)
                    gridDetails.Columns["ItemID"].Visible = false;

                if (gridDetails.Columns["WarehouseID"] != null)
                    gridDetails.Columns["WarehouseID"].Visible = false;

                // ترجمة عناوين الأعمدة
                if (gridDetails.Columns["ItemCode"] != null)
                    gridDetails.Columns["ItemCode"].HeaderText = "كود الصنف";

                if (gridDetails.Columns["ItemName"] != null)
                    gridDetails.Columns["ItemName"].HeaderText = "اسم الصنف";

                if (gridDetails.Columns["Unit"] != null)
                    gridDetails.Columns["Unit"].HeaderText = "وحدة القياس";

                if (gridDetails.Columns["WarehouseName"] != null)
                    gridDetails.Columns["WarehouseName"].HeaderText = "اسم المخزن";

                // تنسيق الجدول
                gridDetails.RightToLeft = RightToLeft.Yes;
                gridDetails.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show(Util.ErrorMessage(ex, "تحميل", "الأصناف"));
            }
        }

        // Validate inputs
        private bool ValidateFields()
        {
            if (string.IsNullOrWhiteSpace(txtItemCode.Text))
            {
                MessageBox.Show("اكتب كود الصنف.");
                txtItemCode.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtItemName.Text))
            {
                MessageBox.Show("اكتب اسم الصنف.");
                txtItemName.Focus();
                return false;
            }

            if (cmbWarehouse.SelectedIndex == -1)
            {
                MessageBox.Show("اختار المخزن.");
                cmbWarehouse.Focus();
                return false;
            }

            if (cmbUnit.SelectedIndex == -1)
            {
                MessageBox.Show("اختار الوحدة.");
                cmbUnit.Focus();
                return false;
            }

            return true;
        }

        // New button
        private void btnNew_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        // Save button
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateFields())
                return;

            try
            {
                Db.Execute(
                    @"INSERT INTO Items
                    (WarehouseID, ItemCode, ItemName, Unit)
                    VALUES
                    (@warehouse, @code, @name, @unit)",

                    new SqlParameter("@warehouse", cmbWarehouse.SelectedValue),
                    new SqlParameter("@code", txtItemCode.Text.Trim()),
                    new SqlParameter("@name", txtItemName.Text.Trim()),
                    new SqlParameter("@unit", cmbUnit.Text)
                );

                MessageBox.Show("تم إضافة الصنف بنجاح.");

                ClearFields();
                LoadItems();
            }
            catch (Exception ex)
            {
                MessageBox.Show(Util.ErrorMessage(ex, "حفظ", "الصنف"));
            }
        }

        // Edit button
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (selectedItemId == 0)
            {
                MessageBox.Show("اختار صنف من الجدول أولاً.");
                return;
            }

            if (!ValidateFields())
                return;

            try
            {
                // لو الصنف عليه حركات: ممنوع تغيير المخزن أو الوحدة (يبوّظ الأرصدة)
                object used = Db.ExecuteScalar(
                    @"SELECT
                        (SELECT COUNT(*) FROM ReceiptDetails WHERE ItemID = @id) +
                        (SELECT COUNT(*) FROM IssueDetails WHERE ItemID = @id)",
                    new SqlParameter("@id", selectedItemId));

                if (Convert.ToInt32(used) > 0)
                {
                    object[] old = null;
                    DataTable cur = Db.GetData(
                        "SELECT WarehouseID, Unit FROM Items WHERE ItemID = @id",
                        new SqlParameter("@id", selectedItemId));

                    if (cur.Rows.Count > 0)
                        old = cur.Rows[0].ItemArray;

                    if (old != null &&
                        (Convert.ToInt32(old[0]) != Convert.ToInt32(cmbWarehouse.SelectedValue) ||
                         !string.Equals(Convert.ToString(old[1]), cmbUnit.Text, StringComparison.OrdinalIgnoreCase)))
                    {
                        MessageBox.Show("لا يمكن تغيير المخزن أو الوحدة لصنف عليه حركات وارد/صرف. يمكنك تعديل الكود والاسم فقط.");
                        return;
                    }
                }

                Db.Execute(
                    @"UPDATE Items
                    SET WarehouseID = @warehouse,
                        ItemCode = @code,
                        ItemName = @name,
                        Unit = @unit
                    WHERE ItemID = @id",

                    new SqlParameter("@warehouse", cmbWarehouse.SelectedValue),
                    new SqlParameter("@code", txtItemCode.Text.Trim()),
                    new SqlParameter("@name", txtItemName.Text.Trim()),
                    new SqlParameter("@unit", cmbUnit.Text),
                    new SqlParameter("@id", selectedItemId)
                );

                MessageBox.Show("تم تعديل الصنف بنجاح.");

                ClearFields();
                LoadItems();
            }
            catch (Exception ex)
            {
                MessageBox.Show(Util.ErrorMessage(ex, "تعديل", "الصنف"));
            }
        }

        // Delete button
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedItemId == 0)
            {
                MessageBox.Show("اختار صنف من الجدول أولاً.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "هل أنت متأكد من حذف الصنف؟",
                "تأكيد الحذف",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
                return;

            try
            {
                Db.Execute(
                    "DELETE FROM Items WHERE ItemID = @id",
                    new SqlParameter("@id", selectedItemId)
                );

                MessageBox.Show("تم حذف الصنف بنجاح.");

                ClearFields();
                LoadItems();
            }
            catch (Exception ex)
            {
                MessageBox.Show(Util.ErrorMessage(ex, "حذف", "الصنف"));
            }
        }

        // Select item from grid
        private void gridDetails_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || gridDetails.Rows[e.RowIndex].IsNewRow)
                return;

            DataGridViewRow row = gridDetails.Rows[e.RowIndex];

            selectedItemId = Convert.ToInt32(row.Cells["ItemID"].Value);

            txtItemCode.Text = row.Cells["ItemCode"].Value.ToString();
            txtItemName.Text = row.Cells["ItemName"].Value.ToString();

            cmbUnit.Text = row.Cells["Unit"].Value.ToString();

            cmbWarehouse.SelectedValue =
                Convert.ToInt32(row.Cells["WarehouseID"].Value);
        }

        // Clear fields
        private void ClearFields()
        {
            selectedItemId = 0;

            txtItemCode.Clear();
            txtItemName.Clear();

            cmbWarehouse.SelectedIndex = -1;
            cmbUnit.SelectedIndex = -1;

            gridDetails.ClearSelection();

            txtItemCode.Focus();
        }

        // Form Load event
        private void ItemsForm_Load(object sender, EventArgs e)
        {
            LoadWarehouses();
            LoadItems();
        }
    }
}
