
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace DyeHouseInventory.Forms
{
    public partial class StockBalanceForm : Form
    {
        private bool isLoading = false;

        public StockBalanceForm()
        {
            InitializeComponent();

            cmbWarehouse.SelectedIndexChanged -=
                cmbWarehouse_SelectedIndexChanged;

            cmbWarehouse.SelectedIndexChanged +=
                cmbWarehouse_SelectedIndexChanged;

            btnPrint.Click -= btnPrint_Click;
            btnPrint.Click += btnPrint_Click;
        }

        private void StockBalanceForm_Load(object sender, EventArgs e)
        {
            LoadWarehouses();

            // شاشة الرصيد للعرض والطباعة فقط
            btnNew.Enabled = false;
            btnSave.Enabled = false;
            btnEdit.Enabled = false;
            btnDelete.Enabled = false;
        }

        // تحميل المخازن
        private void LoadWarehouses()
        {
            try
            {
                isLoading = true;

                DataTable dt = Db.GetData(
                    @"SELECT WarehouseID, WarehouseName
                      FROM Warehouses
                      WHERE IsActive = 1
                      ORDER BY WarehouseName");

                cmbWarehouse.DataSource = dt;
                cmbWarehouse.DisplayMember = "WarehouseName";
                cmbWarehouse.ValueMember = "WarehouseID";
                cmbWarehouse.SelectedIndex = -1;

                gridDetails.DataSource = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    Util.ErrorMessage(ex, "تحميل", "المخازن"),
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                isLoading = false;
            }
        }

        // عند اختيار مخزن
        private void cmbWarehouse_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            if (isLoading || cmbWarehouse.SelectedValue == null)
                return;

            if (cmbWarehouse.SelectedValue is DataRowView)
                return;

            int warehouseId;

            if (!int.TryParse(
                cmbWarehouse.SelectedValue.ToString(),
                out warehouseId))
                return;

            LoadStockBalance(warehouseId);
        }

        // تحميل أرصدة الأصناف
        private void LoadStockBalance(int warehouseId)
        {
            try
            {
                DataTable dt = Db.GetData(
                    @"SELECT
                        ItemCode,
                        ItemName,
                        Unit,
                        TotalReceived,
                        TotalIssued,
                        CurrentBalance
                      FROM vw_StockBalance
                      WHERE WarehouseID = @id
                      ORDER BY ItemName",
                    new SqlParameter("@id", warehouseId));

                gridDetails.DataSource = dt;

                gridDetails.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;

                gridDetails.ReadOnly = true;
                gridDetails.AllowUserToAddRows = false;
                gridDetails.AllowUserToDeleteRows = false;

                gridDetails.SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect;

                gridDetails.Columns["ItemCode"].HeaderText =
                    "كود الصنف";

                gridDetails.Columns["ItemName"].HeaderText =
                    "اسم الصنف";

                gridDetails.Columns["Unit"].HeaderText =
                    "الوحدة";

                gridDetails.Columns["TotalReceived"].HeaderText =
                    "إجمالي الوارد";

                gridDetails.Columns["TotalIssued"].HeaderText =
                    "إجمالي المنصرف";

                gridDetails.Columns["CurrentBalance"].HeaderText =
                    "الرصيد الحالي";

                gridDetails.Columns["TotalReceived"].DefaultCellStyle.Format = Util.QtyGridFormat;
                gridDetails.Columns["TotalIssued"].DefaultCellStyle.Format = Util.QtyGridFormat;
                gridDetails.Columns["CurrentBalance"].DefaultCellStyle.Format = Util.QtyGridFormat;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    Util.ErrorMessage(ex, "تحميل", "رصيد المخزون"),
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // طباعة تقرير أرصدة المخازن
        private void btnPrint_Click(object sender, EventArgs e)
        {
            string reportPath = System.IO.Path.Combine(
                Application.StartupPath,
                "Reports",
                "StockBalanceReport.rpt"
            );

            if (!System.IO.File.Exists(reportPath))
            {
                MessageBox.Show(
                    "ملف تقرير أرصدة المخازن غير موجود داخل مجلد Reports.",
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return;
            }

            string selectionFormula = "";

            // لو تم اختيار مخزن معين نعرض أرصدته فقط
            // لو لم يتم اختيار مخزن نعرض جميع المخازن

            if (cmbWarehouse.SelectedValue != null &&
                !(cmbWarehouse.SelectedValue is DataRowView))
            {
                int warehouseId;

                if (int.TryParse(
                    cmbWarehouse.SelectedValue.ToString(),
                    out warehouseId))
                {
                    selectionFormula =
                        "{vw_StockBalance.WarehouseID} = " + warehouseId;
                }
            }

            try
            {
                // النص الذي يظهر في خانة المخزن في التقرير
                string warehouseTitle = selectionFormula.Length == 0
                    ? "كل المخازن"
                    : cmbWarehouse.Text;

                System.Collections.Generic.Dictionary<string, string> texts =
                    new System.Collections.Generic.Dictionary<string, string>();
                texts["txtWarehouseTitle"] = warehouseTitle;

                ReportViewerForm viewer = new ReportViewerForm(
                    reportPath,
                    selectionFormula,
                    texts
                );

                viewer.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    Util.ErrorMessage(ex, "فتح", "تقرير أرصدة المخازن"),
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
