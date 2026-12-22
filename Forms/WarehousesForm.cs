
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace DyeHouseInventory.Forms
{
    public partial class WarehousesForm : Form
    {
        private int selectedWarehouseId = 0;

        public WarehousesForm()
        {
            InitializeComponent();

            LoadWarehouses();

            btnNew.Click += btnNew_Click;
            btnSave.Click += btnSave_Click;
            btnEdit.Click += btnEdit_Click;
            btnDelete.Click += btnDelete_Click;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.CellClick += dataGridView1_CellClick;
        }


        private void LoadWarehouses()
        {
            try
            {
                dataGridView1.DataSource = Db.GetData(
                    "SELECT WarehouseID, WarehouseName FROM Warehouses ORDER BY WarehouseID");

                // ترجمة عناوين الأعمدة
                dataGridView1.Columns["WarehouseID"].HeaderText = "كود المخزن";
                dataGridView1.Columns["WarehouseName"].HeaderText = "اسم المخزن";

                // تنسيق الجدول
                dataGridView1.RightToLeft = RightToLeft.Yes;
                dataGridView1.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;

                dataGridView1.ReadOnly = true;
                dataGridView1.AllowUserToAddRows = false;
                dataGridView1.SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect;
                dataGridView1.MultiSelect = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(Util.ErrorMessage(ex, "تحميل", "المخازن"));
            }
        }


        private void btnNew_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtWarehouseName.Text))
            {
                MessageBox.Show("اكتب اسم المخزن أولاً.");
                return;
            }

            try
            {
                Db.Execute(
                    "INSERT INTO Warehouses (WarehouseName) VALUES (@name)",
                    new SqlParameter("@name", txtWarehouseName.Text.Trim()));

                MessageBox.Show("تم إضافة المخزن بنجاح.");
                ClearFields();
                LoadWarehouses();
            }
            catch (Exception ex)
            {
                MessageBox.Show(Util.ErrorMessage(ex, "حفظ", "المخزن"));
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (selectedWarehouseId == 0)
            {
                MessageBox.Show("اختار مخزن من الجدول أولاً.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtWarehouseName.Text))
            {
                MessageBox.Show("اكتب اسم المخزن.");
                return;
            }

            try
            {
                Db.Execute(
                    "UPDATE Warehouses SET WarehouseName = @name WHERE WarehouseID = @id",
                    new SqlParameter("@name", txtWarehouseName.Text.Trim()),
                    new SqlParameter("@id", selectedWarehouseId));

                MessageBox.Show("تم تعديل المخزن بنجاح.");
                ClearFields();
                LoadWarehouses();
            }
            catch (Exception ex)
            {
                MessageBox.Show(Util.ErrorMessage(ex, "تعديل", "المخزن"));
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedWarehouseId == 0)
            {
                MessageBox.Show("اختار مخزن من الجدول أولاً.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "هل أنت متأكد من حذف المخزن؟",
                "تأكيد الحذف",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                Db.Execute(
                    "DELETE FROM Warehouses WHERE WarehouseID = @id",
                    new SqlParameter("@id", selectedWarehouseId));

                MessageBox.Show("تم حذف المخزن.");
                ClearFields();
                LoadWarehouses();
            }
            catch (Exception ex)
            {
                MessageBox.Show(Util.ErrorMessage(ex, "حذف", "المخزن"));
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dataGridView1.Rows[e.RowIndex].IsNewRow)
                return;

            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

            selectedWarehouseId = Convert.ToInt32(row.Cells["WarehouseID"].Value);
            txtWarehouseName.Text = row.Cells["WarehouseName"].Value.ToString();
        }

        private void ClearFields()
        {
            selectedWarehouseId = 0;
            txtWarehouseName.Clear();
            dataGridView1.ClearSelection();
            txtWarehouseName.Focus();
        }
    }
}
