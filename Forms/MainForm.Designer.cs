using System;

namespace DyeHouseInventory.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button btnWarehouses, btnItems, btnReceipt, btnIssue, btnStock;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.btnWarehouses = new System.Windows.Forms.Button();
            this.btnItems = new System.Windows.Forms.Button();
            this.btnReceipt = new System.Windows.Forms.Button();
            this.btnIssue = new System.Windows.Forms.Button();
            this.btnStock = new System.Windows.Forms.Button();
            this.btnSupplires = new System.Windows.Forms.Button();
            this.btnCustomers = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnWarehouses
            // 
            this.btnWarehouses.Location = new System.Drawing.Point(57, 43);
            this.btnWarehouses.Name = "btnWarehouses";
            this.btnWarehouses.Size = new System.Drawing.Size(240, 34);
            this.btnWarehouses.TabIndex = 0;
            this.btnWarehouses.Text = "المخازن";
            this.btnWarehouses.Click += new System.EventHandler(this.btnWarehouses_Click);
            // 
            // btnItems
            // 
            this.btnItems.Location = new System.Drawing.Point(353, 43);
            this.btnItems.Name = "btnItems";
            this.btnItems.Size = new System.Drawing.Size(240, 34);
            this.btnItems.TabIndex = 1;
            this.btnItems.Text = " الأصناف";
            // 
            // btnReceipt
            // 
            this.btnReceipt.Location = new System.Drawing.Point(57, 131);
            this.btnReceipt.Name = "btnReceipt";
            this.btnReceipt.Size = new System.Drawing.Size(240, 34);
            this.btnReceipt.TabIndex = 2;
            this.btnReceipt.Text = " إذن توريد";
            // 
            // btnIssue
            // 
            this.btnIssue.Location = new System.Drawing.Point(353, 131);
            this.btnIssue.Name = "btnIssue";
            this.btnIssue.Size = new System.Drawing.Size(240, 34);
            this.btnIssue.TabIndex = 3;
            this.btnIssue.Text = " إذن صرف";
            // 
            // btnStock
            // 
            this.btnStock.Location = new System.Drawing.Point(201, 316);
            this.btnStock.Name = "btnStock";
            this.btnStock.Size = new System.Drawing.Size(240, 34);
            this.btnStock.TabIndex = 4;
            this.btnStock.Text = " أرصدة المخزون";
            // 
            // btnSupplires
            // 
            this.btnSupplires.Location = new System.Drawing.Point(57, 226);
            this.btnSupplires.Name = "btnSupplires";
            this.btnSupplires.Size = new System.Drawing.Size(240, 34);
            this.btnSupplires.TabIndex = 5;
            this.btnSupplires.Text = "الموردين";
            this.btnSupplires.UseVisualStyleBackColor = true;
            // 
            // btnCustomers
            // 
            this.btnCustomers.Location = new System.Drawing.Point(353, 235);
            this.btnCustomers.Name = "btnCustomers";
            this.btnCustomers.Size = new System.Drawing.Size(240, 34);
            this.btnCustomers.TabIndex = 6;
            this.btnCustomers.Text = "العملاء";
            this.btnCustomers.UseVisualStyleBackColor = true;
            // 
            // MainForm
            // 
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(682, 420);
            this.Controls.Add(this.btnCustomers);
            this.Controls.Add(this.btnSupplires);
            this.Controls.Add(this.btnWarehouses);
            this.Controls.Add(this.btnItems);
            this.Controls.Add(this.btnReceipt);
            this.Controls.Add(this.btnIssue);
            this.Controls.Add(this.btnStock);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "MainForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "الصفحه الرئيسيه";
            
            this.ResumeLayout(false);

        }

        

        private System.Windows.Forms.Button btnSupplires;
        private System.Windows.Forms.Button btnCustomers;
    }
}
