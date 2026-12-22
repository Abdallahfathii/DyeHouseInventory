
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace DyeHouseInventory.Forms
{
    public partial class CustomerForm : Form
    {
        private int selectedCustomerId = 0;

        public CustomerForm()
        {
            InitializeComponent();

            btnNew.Click += btnNew_Click;
            btnSave.Click += btnSave_Click;
            btnEdit.Click += btnEdit_Click;
            btnDelete.Click += btnDelete_Click;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.CellClick += dataGridView1_CellClick;
        }

        // Load customers
        private void LoadCustomers()
        {
            try
            {
                dataGridView1.DataSource = Db.GetData(
                    @"SELECT CustomerID, CustomerName, Phone
              FROM Customers
              ORDER BY CustomerID");

                if (dataGridView1.Columns["CustomerID"] != null)
                {
                    dataGridView1.Columns["CustomerID"].Visible = false;
                }

                if (dataGridView1.Columns["CustomerName"] != null)
                {
                    dataGridView1.Columns["CustomerName"].HeaderText = "اسم العميل";
                }

                if (dataGridView1.Columns["Phone"] != null)
                {
                    dataGridView1.Columns["Phone"].HeaderText = "رقم الهاتف";
                }

                dataGridView1.RightToLeft = RightToLeft.Yes;
                dataGridView1.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show(Util.ErrorMessage(ex, "تحميل", "العملاء"));
            }
        }

        // Validate fields
        private bool ValidateFields()
        {
            if (string.IsNullOrWhiteSpace(txtCustomer.Text))
            {
                MessageBox.Show("اكتب اسم العميل.");
                txtCustomer.Focus();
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
                    @"INSERT INTO Customers (CustomerName, Phone)
                      VALUES (@name, @phone)",

                    new SqlParameter("@name", txtCustomer.Text.Trim()),

                    new SqlParameter("@phone",
                        string.IsNullOrWhiteSpace(txtPhone.Text)
                        ? (object)DBNull.Value
                        : txtPhone.Text.Trim())
                );

                MessageBox.Show("تم إضافة العميل بنجاح.");

                ClearFields();
                LoadCustomers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(Util.ErrorMessage(ex, "حفظ", "العميل"));
            }
        }

        // Edit
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (selectedCustomerId == 0)
            {
                MessageBox.Show("اختار عميل من الجدول أولاً.");
                return;
            }

            if (!ValidateFields())
                return;

            try
            {
                Db.Execute(
                    @"UPDATE Customers
                      SET CustomerName = @name,
                          Phone = @phone
                      WHERE CustomerID = @id",

                    new SqlParameter("@name", txtCustomer.Text.Trim()),

                    new SqlParameter("@phone",
                        string.IsNullOrWhiteSpace(txtPhone.Text)
                        ? (object)DBNull.Value
                        : txtPhone.Text.Trim()),

                    new SqlParameter("@id", selectedCustomerId)
                );

                MessageBox.Show("تم تعديل بيانات العميل بنجاح.");

                ClearFields();
                LoadCustomers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(Util.ErrorMessage(ex, "تعديل", "العميل"));
            }
        }

        // Delete
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedCustomerId == 0)
            {
                MessageBox.Show("اختار عميل من الجدول أولاً.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "هل أنت متأكد من حذف العميل؟",
                "تأكيد الحذف",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
                return;

            try
            {
                Db.Execute(
                    "DELETE FROM Customers WHERE CustomerID = @id",
                    new SqlParameter("@id", selectedCustomerId)
                );

                MessageBox.Show("تم حذف العميل بنجاح.");

                ClearFields();
                LoadCustomers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(Util.ErrorMessage(ex, "حذف", "العميل"));
            }
        }

        // Select customer from grid
        private void dataGridView1_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dataGridView1.Rows[e.RowIndex].IsNewRow)
                return;

            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

            selectedCustomerId =
                Convert.ToInt32(row.Cells["CustomerID"].Value);

            txtCustomer.Text =
                row.Cells["CustomerName"].Value.ToString();

            txtPhone.Text =
                row.Cells["Phone"].Value == DBNull.Value
                ? ""
                : row.Cells["Phone"].Value.ToString();
        }

        // Clear fields
        private void ClearFields()
        {
            selectedCustomerId = 0;

            txtCustomer.Clear();
            txtPhone.Clear();

            dataGridView1.ClearSelection();

            txtCustomer.Focus();
        }

        // Form Load
        private void CustomerForm_Load(object sender, EventArgs e)
        {
            LoadCustomers();
        }
    }
}
