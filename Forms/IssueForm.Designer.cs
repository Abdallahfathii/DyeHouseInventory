namespace DyeHouseInventory.Forms
{
    partial class IssueForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lbltxtIssueNo;
        private System.Windows.Forms.TextBox txtIssueNo;
        private System.Windows.Forms.Label lbltxtDate;
        private System.Windows.Forms.TextBox txtDate;
        private System.Windows.Forms.Label lblcmbWarehouse;
        private System.Windows.Forms.ComboBox cmbWarehouse;
        private System.Windows.Forms.Label lblcmbDepartment;
        private System.Windows.Forms.ComboBox cmbDepartment;
        private System.Windows.Forms.Label lbltxtNotes;
        private System.Windows.Forms.TextBox txtNotes;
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
            this.lbltxtIssueNo = new System.Windows.Forms.Label();
            this.txtIssueNo = new System.Windows.Forms.TextBox();
            this.lbltxtDate = new System.Windows.Forms.Label();
            this.txtDate = new System.Windows.Forms.TextBox();
            this.lblcmbWarehouse = new System.Windows.Forms.Label();
            this.cmbWarehouse = new System.Windows.Forms.ComboBox();
            this.lblcmbDepartment = new System.Windows.Forms.Label();
            this.cmbDepartment = new System.Windows.Forms.ComboBox();
            this.lbltxtNotes = new System.Windows.Forms.Label();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.gridDetails = new System.Windows.Forms.DataGridView();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.gridDetails)).BeginInit();
            this.SuspendLayout();
            // 
            // lbltxtIssueNo
            // 
            this.lbltxtIssueNo.Location = new System.Drawing.Point(30, 35);
            this.lbltxtIssueNo.Name = "lbltxtIssueNo";
            this.lbltxtIssueNo.Size = new System.Drawing.Size(130, 28);
            this.lbltxtIssueNo.TabIndex = 0;
            this.lbltxtIssueNo.Text = "رقم الإذن";
            this.lbltxtIssueNo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtIssueNo
            // 
            this.txtIssueNo.Location = new System.Drawing.Point(175, 35);
            this.txtIssueNo.Name = "txtIssueNo";
            this.txtIssueNo.Size = new System.Drawing.Size(260, 27);
            this.txtIssueNo.TabIndex = 1;
            // 
            // lbltxtDate
            // 
            this.lbltxtDate.Location = new System.Drawing.Point(30, 83);
            this.lbltxtDate.Name = "lbltxtDate";
            this.lbltxtDate.Size = new System.Drawing.Size(130, 28);
            this.lbltxtDate.TabIndex = 2;
            this.lbltxtDate.Text = " التاريخ";
            this.lbltxtDate.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtDate
            // 
            this.txtDate.Location = new System.Drawing.Point(175, 83);
            this.txtDate.Name = "txtDate";
            this.txtDate.Size = new System.Drawing.Size(260, 27);
            this.txtDate.TabIndex = 3;
            // 
            // lblcmbWarehouse
            // 
            this.lblcmbWarehouse.Location = new System.Drawing.Point(30, 131);
            this.lblcmbWarehouse.Name = "lblcmbWarehouse";
            this.lblcmbWarehouse.Size = new System.Drawing.Size(130, 28);
            this.lblcmbWarehouse.TabIndex = 4;
            this.lblcmbWarehouse.Text = " المخزن";
            this.lblcmbWarehouse.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmbWarehouse
            // 
            this.cmbWarehouse.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbWarehouse.Location = new System.Drawing.Point(175, 131);
            this.cmbWarehouse.Name = "cmbWarehouse";
            this.cmbWarehouse.Size = new System.Drawing.Size(260, 28);
            this.cmbWarehouse.TabIndex = 5;
            // 
            // lblcmbDepartment
            // 
            this.lblcmbDepartment.Location = new System.Drawing.Point(30, 179);
            this.lblcmbDepartment.Name = "lblcmbDepartment";
            this.lblcmbDepartment.Size = new System.Drawing.Size(130, 28);
            this.lblcmbDepartment.TabIndex = 6;
            this.lblcmbDepartment.Text = "العميل";
            this.lblcmbDepartment.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmbDepartment
            // 
            this.cmbDepartment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDepartment.Location = new System.Drawing.Point(175, 179);
            this.cmbDepartment.Name = "cmbDepartment";
            this.cmbDepartment.Size = new System.Drawing.Size(260, 28);
            this.cmbDepartment.TabIndex = 7;
            // 
            // lbltxtNotes
            // 
            this.lbltxtNotes.Location = new System.Drawing.Point(30, 227);
            this.lbltxtNotes.Name = "lbltxtNotes";
            this.lbltxtNotes.Size = new System.Drawing.Size(130, 28);
            this.lbltxtNotes.TabIndex = 8;
            this.lbltxtNotes.Text = " ملاحظات";
            this.lbltxtNotes.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtNotes
            // 
            this.txtNotes.Location = new System.Drawing.Point(175, 227);
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(260, 27);
            this.txtNotes.TabIndex = 9;
            // 
            // gridDetails
            // 
            this.gridDetails.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridDetails.BackgroundColor = System.Drawing.Color.White;
            this.gridDetails.ColumnHeadersHeight = 29;
            this.gridDetails.Location = new System.Drawing.Point(30, 285);
            this.gridDetails.Name = "gridDetails";
            this.gridDetails.RowHeadersWidth = 51;
            this.gridDetails.Size = new System.Drawing.Size(900, 250);
            this.gridDetails.TabIndex = 10;
            // 
            // btnNew
            // 
            this.btnNew.Location = new System.Drawing.Point(30, 560);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(100, 34);
            this.btnNew.TabIndex = 11;
            this.btnNew.Text = "جديد";
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(145, 560);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(100, 34);
            this.btnSave.TabIndex = 12;
            this.btnSave.Text = "حفظ";
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(260, 560);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(100, 34);
            this.btnEdit.TabIndex = 13;
            this.btnEdit.Text = "تعديل";
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(375, 560);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(100, 34);
            this.btnDelete.TabIndex = 14;
            this.btnDelete.Text = "حذف";
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(490, 560);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(100, 34);
            this.btnPrint.TabIndex = 15;
            this.btnPrint.Text = "طباعه";
            // 
            // IssueForm
            // 
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(982, 603);
            this.Controls.Add(this.lbltxtIssueNo);
            this.Controls.Add(this.txtIssueNo);
            this.Controls.Add(this.lbltxtDate);
            this.Controls.Add(this.txtDate);
            this.Controls.Add(this.lblcmbWarehouse);
            this.Controls.Add(this.cmbWarehouse);
            this.Controls.Add(this.lblcmbDepartment);
            this.Controls.Add(this.cmbDepartment);
            this.Controls.Add(this.lbltxtNotes);
            this.Controls.Add(this.txtNotes);
            this.Controls.Add(this.gridDetails);
            this.Controls.Add(this.btnNew);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnPrint);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "IssueForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "إذن صرف";
            this.Load += new System.EventHandler(this.IssueForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridDetails)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
