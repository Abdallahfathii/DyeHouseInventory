using System;

namespace DyeHouseInventory.Forms
{
    partial class WarehousesForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lbltxtWarehouseName;
        private System.Windows.Forms.TextBox txtWarehouseName;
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
            this.lbltxtWarehouseName = new System.Windows.Forms.Label();
            this.txtWarehouseName = new System.Windows.Forms.TextBox();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // lbltxtWarehouseName
            // 
            this.lbltxtWarehouseName.Location = new System.Drawing.Point(30, 35);
            this.lbltxtWarehouseName.Name = "lbltxtWarehouseName";
            this.lbltxtWarehouseName.Size = new System.Drawing.Size(130, 28);
            this.lbltxtWarehouseName.TabIndex = 0;
            this.lbltxtWarehouseName.Text = " اسم المخزن";
            this.lbltxtWarehouseName.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtWarehouseName
            // 
            this.txtWarehouseName.Location = new System.Drawing.Point(175, 35);
            this.txtWarehouseName.Name = "txtWarehouseName";
            this.txtWarehouseName.Size = new System.Drawing.Size(260, 27);
            this.txtWarehouseName.TabIndex = 1;
            // 
            // btnNew
            // 
            this.btnNew.Location = new System.Drawing.Point(30, 560);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(100, 34);
            this.btnNew.TabIndex = 2;
            this.btnNew.Text = "جديد";
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(145, 560);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(100, 34);
            this.btnSave.TabIndex = 3;
            this.btnSave.Text = "حفظ";
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(260, 560);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(100, 34);
            this.btnEdit.TabIndex = 4;
            this.btnEdit.Text = "تعديل";
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(375, 560);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(100, 34);
            this.btnDelete.TabIndex = 5;
            this.btnDelete.Text = "حذف";
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(12, 226);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(924, 300);
            this.dataGridView1.TabIndex = 7;
            // 
            // WarehousesForm
            // 
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(982, 603);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.lbltxtWarehouseName);
            this.Controls.Add(this.txtWarehouseName);
            this.Controls.Add(this.btnNew);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnDelete);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "WarehousesForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = " المخازن";
            this.Load += new System.EventHandler(this.WarehousesForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.DataGridView dataGridView1;
        private void WarehousesForm_Load(object sender, EventArgs e)
        {
            LoadWarehouses();
        }
    }
}
