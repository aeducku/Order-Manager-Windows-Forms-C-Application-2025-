using System.Windows.Forms;

namespace CafeOrderManager
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtItemName;
        private NumericUpDown numQuantity;
        private NumericUpDown numUnitPrice;
        private ListBox lstOrders;
        private Button btnAdd;
        private Button btnRemove;
        private Button btnSave;
        private Button btnLoad;
        private TextBox txtSearch;
        private Label lblTotalOrders;
        private Label lblTotalRevenue;
        private Label labelItem;
        private Label labelQty;
        private Label labelPrice;
        private Label labelSearch;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtItemName = new System.Windows.Forms.TextBox();
            this.numQuantity = new System.Windows.Forms.NumericUpDown();
            this.numUnitPrice = new System.Windows.Forms.NumericUpDown();
            this.lstOrders = new System.Windows.Forms.ListBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnRemove = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnLoad = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblTotalOrders = new System.Windows.Forms.Label();
            this.lblTotalRevenue = new System.Windows.Forms.Label();
            this.labelItem = new System.Windows.Forms.Label();
            this.labelQty = new System.Windows.Forms.Label();
            this.labelPrice = new System.Windows.Forms.Label();
            this.labelSearch = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUnitPrice)).BeginInit();
            this.SuspendLayout();
            this.txtItemName.Location = new System.Drawing.Point(24, 44);
            this.txtItemName.Name = "txtItemName";
            this.txtItemName.Size = new System.Drawing.Size(200, 23);
            this.txtItemName.TabIndex = 0;
            this.numQuantity.Location = new System.Drawing.Point(244, 44);
            this.numQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numQuantity.Name = "numQuantity";
            this.numQuantity.Size = new System.Drawing.Size(80, 23);
            this.numQuantity.TabIndex = 1;
            this.numQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            this.numUnitPrice.DecimalPlaces = 2;
            this.numUnitPrice.Location = new System.Drawing.Point(344, 44);
            this.numUnitPrice.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.numUnitPrice.Name = "numUnitPrice";
            this.numUnitPrice.Size = new System.Drawing.Size(100, 23);
            this.numUnitPrice.TabIndex = 2;
            this.lstOrders.FormattingEnabled = true;
            this.lstOrders.ItemHeight = 15;
            this.lstOrders.Location = new System.Drawing.Point(24, 116);
            this.lstOrders.Name = "lstOrders";
            this.lstOrders.Size = new System.Drawing.Size(580, 214);
            this.lstOrders.TabIndex = 6;
            this.btnAdd.Location = new System.Drawing.Point(470, 43);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(70, 25);
            this.btnAdd.TabIndex = 3;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            this.btnRemove.Location = new System.Drawing.Point(546, 43);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(70, 25);
            this.btnRemove.TabIndex = 4;
            this.btnRemove.Text = "Remove";
            this.btnRemove.UseVisualStyleBackColor = true;
            this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);
            this.btnSave.Location = new System.Drawing.Point(470, 347);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(70, 25);
            this.btnSave.TabIndex = 7;
            this.btnSave.Text = "Save...";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.btnLoad.Location = new System.Drawing.Point(546, 347);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(70, 25);
            this.btnLoad.TabIndex = 8;
            this.btnLoad.Text = "Load...";
            this.btnLoad.UseVisualStyleBackColor = true;
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
            this.txtSearch.Location = new System.Drawing.Point(24, 88);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(260, 23);
            this.txtSearch.TabIndex = 5;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            this.lblTotalOrders.AutoSize = true;
            this.lblTotalOrders.Location = new System.Drawing.Point(24, 352);
            this.lblTotalOrders.Name = "lblTotalOrders";
            this.lblTotalOrders.Size = new System.Drawing.Size(78, 15);
            this.lblTotalOrders.TabIndex = 9;
            this.lblTotalOrders.Text = "Total orders: 0";
            this.lblTotalRevenue.AutoSize = true;
            this.lblTotalRevenue.Location = new System.Drawing.Point(24, 376);
            this.lblTotalRevenue.Name = "lblTotalRevenue";
            this.lblTotalRevenue.Size = new System.Drawing.Size(93, 15);
            this.lblTotalRevenue.TabIndex = 10;
            this.lblTotalRevenue.Text = "Total revenue: 0";
            this.labelItem.AutoSize = true;
            this.labelItem.Location = new System.Drawing.Point(24, 26);
            this.labelItem.Name = "labelItem";
            this.labelItem.Size = new System.Drawing.Size(63, 15);
            this.labelItem.TabIndex = 11;
            this.labelItem.Text = "Item name";
            this.labelQty.AutoSize = true;
            this.labelQty.Location = new System.Drawing.Point(244, 26);
            this.labelQty.Name = "labelQty";
            this.labelQty.Size = new System.Drawing.Size(53, 15);
            this.labelQty.TabIndex = 12;
            this.labelQty.Text = "Quantity";
            this.labelPrice.AutoSize = true;
            this.labelPrice.Location = new System.Drawing.Point(344, 26);
            this.labelPrice.Name = "labelPrice";
            this.labelPrice.Size = new System.Drawing.Size(33, 15);
            this.labelPrice.TabIndex = 13;
            this.labelPrice.Text = "Price";
            this.labelSearch.AutoSize = true;
            this.labelSearch.Location = new System.Drawing.Point(24, 70);
            this.labelSearch.Name = "labelSearch";
            this.labelSearch.Size = new System.Drawing.Size(42, 15);
            this.labelSearch.TabIndex = 14;
            this.labelSearch.Text = "Search";
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(624, 411);
            this.Controls.Add(this.labelSearch);
            this.Controls.Add(this.labelPrice);
            this.Controls.Add(this.labelQty);
            this.Controls.Add(this.labelItem);
            this.Controls.Add(this.lblTotalRevenue);
            this.Controls.Add(this.lblTotalOrders);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnRemove);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.lstOrders);
            this.Controls.Add(this.numUnitPrice);
            this.Controls.Add(this.numQuantity);
            this.Controls.Add(this.txtItemName);
            this.Name = "MainForm";
            this.Text = "Cafe Order Manager";
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUnitPrice)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
