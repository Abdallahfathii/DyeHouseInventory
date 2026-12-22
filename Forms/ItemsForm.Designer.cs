namespace DyeHouseInventory.Forms
{
    partial class ItemsForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lbltxtItemCode;
        private System.Windows.Forms.TextBox txtItemCode;
        private System.Windows.Forms.Label lbltxtItemName;
        private System.Windows.Forms.TextBox txtItemName;
        private System.Windows.Forms.Label lblcmbWarehouse;
        private System.Windows.Forms.ComboBox cmbWarehouse;
        private System.Windows.Forms.Label lblcmbUnit;
        private System.Windows.Forms.ComboBox cmbUnit;
        private System.Windows.Forms.DataGridView gridDetails;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lbltxtItemCode = new System.Windows.Forms.Label();
            this.txtItemCode = new System.Windows.Forms.TextBox();
            this.lbltxtItemName = new System.Windows.Forms.Label();
            this.txtItemName = new System.Windows.Forms.TextBox();
            this.lblcmbWarehouse = new System.Windows.Forms.Label();
            this.cmbWarehouse = new System.Windows.Forms.ComboBox();
            this.lblcmbUnit = new System.Windows.Forms.Label();
            this.cmbUnit = new System.Windows.Forms.ComboBox();
            this.gridDetails = new System.Windows.Forms.DataGridView();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.gridDetails)).BeginInit();
            this.SuspendLayout();
            // 
            // lbltxtItemCode
            // 
            this.lbltxtItemCode.Location = new System.Drawing.Point(30, 35);
            this.lbltxtItemCode.Name = "lbltxtItemCode";
            this.lbltxtItemCode.Size = new System.Drawing.Size(130, 28);
            this.lbltxtItemCode.TabIndex = 0;
            this.lbltxtItemCode.Text = "كود الصنف";
            this.lbltxtItemCode.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtItemCode
            // 
            this.txtItemCode.Location = new System.Drawing.Point(175, 35);
            this.txtItemCode.Name = "txtItemCode";
            this.txtItemCode.Size = new System.Drawing.Size(260, 27);
            this.txtItemCode.TabIndex = 1;
            // 
            // lbltxtItemName
            // 
            this.lbltxtItemName.Location = new System.Drawing.Point(30, 83);
            this.lbltxtItemName.Name = "lbltxtItemName";
            this.lbltxtItemName.Size = new System.Drawing.Size(130, 28);
            this.lbltxtItemName.TabIndex = 2;
            this.lbltxtItemName.Text = "اسم الصنف";
            this.lbltxtItemName.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtItemName
            // 
            this.txtItemName.Location = new System.Drawing.Point(175, 83);
            this.txtItemName.Name = "txtItemName";
            this.txtItemName.Size = new System.Drawing.Size(260, 27);
            this.txtItemName.TabIndex = 3;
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
            // lblcmbUnit
            // 
            this.lblcmbUnit.Location = new System.Drawing.Point(30, 179);
            this.lblcmbUnit.Name = "lblcmbUnit";
            this.lblcmbUnit.Size = new System.Drawing.Size(130, 28);
            this.lblcmbUnit.TabIndex = 6;
            this.lblcmbUnit.Text = "الوحدة";
            this.lblcmbUnit.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmbUnit
            // 
            this.cmbUnit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUnit.Location = new System.Drawing.Point(175, 179);
            this.cmbUnit.Name = "cmbUnit";
            this.cmbUnit.Size = new System.Drawing.Size(260, 28);
            this.cmbUnit.TabIndex = 7;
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
            this.gridDetails.TabIndex = 8;
            // 
            // btnNew
            // 
            this.btnNew.Location = new System.Drawing.Point(30, 560);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(100, 34);
            this.btnNew.TabIndex = 9;
            this.btnNew.Text = "جديد";
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(145, 560);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(100, 34);
            this.btnSave.TabIndex = 10;
            this.btnSave.Text = "حفظ";
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(260, 560);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(100, 34);
            this.btnEdit.TabIndex = 11;
            this.btnEdit.Text = "تعديل";
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(375, 560);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(100, 34);
            this.btnDelete.TabIndex = 12;
            this.btnDelete.Text = "حذف";
            // 
            // ItemsForm
            // 
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(982, 603);
            this.Controls.Add(this.lbltxtItemCode);
            this.Controls.Add(this.txtItemCode);
            this.Controls.Add(this.lbltxtItemName);
            this.Controls.Add(this.txtItemName);
            this.Controls.Add(this.lblcmbWarehouse);
            this.Controls.Add(this.cmbWarehouse);
            this.Controls.Add(this.lblcmbUnit);
            this.Controls.Add(this.cmbUnit);
            this.Controls.Add(this.gridDetails);
            this.Controls.Add(this.btnNew);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnDelete);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "ItemsForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "الأصناف";
            this.Load += new System.EventHandler(this.ItemsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridDetails)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
