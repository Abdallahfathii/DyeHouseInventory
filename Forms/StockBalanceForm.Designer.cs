namespace DyeHouseInventory.Forms
{
    partial class StockBalanceForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblcmbWarehouse;
        private System.Windows.Forms.ComboBox cmbWarehouse;
        private System.Windows.Forms.DataGridView gridDetails;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnPrint;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblcmbWarehouse = new System.Windows.Forms.Label();
            this.cmbWarehouse = new System.Windows.Forms.ComboBox();
            this.gridDetails = new System.Windows.Forms.DataGridView();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.gridDetails)).BeginInit();
            this.SuspendLayout();
            // 
            // lblcmbWarehouse
            // 
            this.lblcmbWarehouse.Location = new System.Drawing.Point(30, 35);
            this.lblcmbWarehouse.Name = "lblcmbWarehouse";
            this.lblcmbWarehouse.Size = new System.Drawing.Size(130, 28);
            this.lblcmbWarehouse.TabIndex = 0;
            this.lblcmbWarehouse.Text = "المخزن";
            this.lblcmbWarehouse.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmbWarehouse
            // 
            this.cmbWarehouse.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbWarehouse.Location = new System.Drawing.Point(175, 35);
            this.cmbWarehouse.Name = "cmbWarehouse";
            this.cmbWarehouse.Size = new System.Drawing.Size(260, 28);
            this.cmbWarehouse.TabIndex = 1;
            // 
            // gridDetails
            // 
            this.gridDetails.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridDetails.BackgroundColor = System.Drawing.Color.White;
            this.gridDetails.ColumnHeadersHeight = 29;
            this.gridDetails.Location = new System.Drawing.Point(30, 260);
            this.gridDetails.Name = "gridDetails";
            this.gridDetails.RowHeadersWidth = 51;
            this.gridDetails.Size = new System.Drawing.Size(900, 250);
            this.gridDetails.TabIndex = 2;
            // 
            // btnNew
            // 
            this.btnNew.Location = new System.Drawing.Point(30, 560);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(100, 34);
            this.btnNew.TabIndex = 3;
            this.btnNew.Text = "جديد";
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(145, 560);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(100, 34);
            this.btnSave.TabIndex = 4;
            this.btnSave.Text = "حفظ";
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(260, 560);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(100, 34);
            this.btnEdit.TabIndex = 5;
            this.btnEdit.Text = "تعديل";
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(375, 560);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(100, 34);
            this.btnDelete.TabIndex = 6;
            this.btnDelete.Text = "حذف";
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(490, 560);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(100, 34);
            this.btnPrint.TabIndex = 7;
            this.btnPrint.Text = "طباعه";
            // 
            // StockBalanceForm
            // 
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(982, 603);
            this.Controls.Add(this.lblcmbWarehouse);
            this.Controls.Add(this.cmbWarehouse);
            this.Controls.Add(this.gridDetails);
            this.Controls.Add(this.btnNew);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnPrint);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "StockBalanceForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = " أرصدة المخزون";
            this.Load += new System.EventHandler(this.StockBalanceForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridDetails)).EndInit();
            this.ResumeLayout(false);

        }
    }
}
