using System;
using System.Windows.Forms;

namespace DyeHouseInventory.Forms
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            btnItems.Click += (s, e) => Open(new ItemsForm());
            btnReceipt.Click += (s, e) => Open(new ReceiptForm());
            btnIssue.Click += (s, e) => Open(new IssueForm());
            btnStock.Click += (s, e) => Open(new StockBalanceForm());
            btnSupplires.Click += (s, e) => Open(new SuppliersForm());
            btnCustomers.Click += (s, e) => Open(new CustomerForm());
        }

        // فتح النافذة ثم التخلص منها حتى لا تتراكم في الذاكرة
        private void Open(Form form)
        {
            using (form)
            {
                form.ShowDialog(this);
            }
        }

        private void btnWarehouses_Click(object sender, EventArgs e)
        {
            Open(new WarehousesForm());
        }
    }
}