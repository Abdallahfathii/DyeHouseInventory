
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace DyeHouseInventory.Forms
{
    public partial class SuppliersForm : Form
    {
        private int selectedSupplierId = 0;

        public SuppliersForm()
        {
            InitializeComponent();

            btnNew.Click += btnNew_Click;
            btnSave.Click += btnSave_Click;
            btnEdit.Click += btnEdit_Click;
            btnDelete.Click += btnDelete_Click;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.CellClick += dataGridView1_CellClick;

            LoadSuppliers();
        }

        // Load suppliers
        private void LoadSuppliers()
        {
            try
            {
                dataGridView1.DataSource = Db.GetData(
                    @"SELECT SupplierID, SupplierName, Phone
              FROM Suppliers
              ORDER BY SupplierID");

                // إخفاء رقم المورد
                if (dataGridView1.Columns["SupplierID"] != null)
                    dataGridView1.Columns["SupplierID"].Visible = false;

                // ترجمة عناوين الأعمدة
                if (dataGridView1.Columns["SupplierName"] != null)
                    dataGridView1.Columns["SupplierName"].HeaderText = "اسم المورد";

                if (dataGridView1.Columns["Phone"] != null)
                    dataGridView1.Columns["Phone"].HeaderText = "رقم الهاتف";

                // تنسيق الجدول
                dataGridView1.RightToLeft = RightToLeft.Yes;
                dataGridView1.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show(Util.ErrorMessage(ex, "تحميل", "الموردين"));
            }
        }

        // Validate inputs
        private bool ValidateFields()
        {
            if (string.IsNullOrWhiteSpace(txtSupplerName.Text))
            {
                MessageBox.Show("اكتب اسم المورد.");
                txtSupplerName.Focus();
                return false;
            }

            return true;
        }

        // New
        private void btnNew_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        // Save
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateFields())
                return;

            try
            {
                Db.Execute(
                    @"INSERT INTO Suppliers (SupplierName, Phone)
                      VALUES (@name, @phone)",

                    new SqlParameter("@name", txtSupplerName.Text.Trim()),
                    new SqlParameter("@phone",
                        string.IsNullOrWhiteSpace(txtSupplerPhone.Text)
                        ? (object)DBNull.Value
                        : txtSupplerPhone.Text.Trim())
                );

                MessageBox.Show("تم إضافة المورد بنجاح.");

                ClearFields();
                LoadSuppliers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(Util.ErrorMessage(ex, "حفظ", "المورد"));
            }
        }

        // Edit
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (selectedSupplierId == 0)
            {
                MessageBox.Show("اختار مورد من الجدول أولاً.");
                return;
            }

            if (!ValidateFields())
                return;

            try
            {
                Db.Execute(
                    @"UPDATE Suppliers
                      SET SupplierName = @name,
                          Phone = @phone
                      WHERE SupplierID = @id",

                    new SqlParameter("@name", txtSupplerName.Text.Trim()),
                    new SqlParameter("@phone",
                        string.IsNullOrWhiteSpace(txtSupplerPhone.Text)
                        ? (object)DBNull.Value
                        : txtSupplerPhone.Text.Trim()),
                    new SqlParameter("@id", selectedSupplierId)
                );

                MessageBox.Show("تم تعديل المورد بنجاح.");

                ClearFields();
                LoadSuppliers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(Util.ErrorMessage(ex, "تعديل", "المورد"));
            }
        }

        // Delete
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedSupplierId == 0)
            {
                MessageBox.Show("اختار مورد من الجدول أولاً.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "هل أنت متأكد من حذف المورد؟",
                "تأكيد الحذف",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
                return;

            try
            {
                Db.Execute(
                    "DELETE FROM Suppliers WHERE SupplierID = @id",
                    new SqlParameter("@id", selectedSupplierId)
                );

                MessageBox.Show("تم حذف المورد بنجاح.");

                ClearFields();
                LoadSuppliers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(Util.ErrorMessage(ex, "حذف", "المورد"));
            }
        }

        // Select supplier from grid
        private void dataGridView1_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dataGridView1.Rows[e.RowIndex].IsNewRow)
                return;

            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

            selectedSupplierId =
                Convert.ToInt32(row.Cells["SupplierID"].Value);

            txtSupplerName.Text =
                row.Cells["SupplierName"].Value.ToString();

            txtSupplerPhone.Text =
                row.Cells["Phone"].Value == DBNull.Value
                ? ""
                : row.Cells["Phone"].Value.ToString();
        }

        // Clear fields
        private void ClearFields()
        {
            selectedSupplierId = 0;

            txtSupplerName.Clear();
            txtSupplerPhone.Clear();

            dataGridView1.ClearSelection();

            txtSupplerName.Focus();
        }

        // Form Load
        private void SuppliersForm_Load(object sender, EventArgs e)
        {
            LoadSuppliers();
        }
    }
}
