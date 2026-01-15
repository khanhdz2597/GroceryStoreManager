namespace GroceryStoreManager.UI
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvProducts = new DataGridView();
            txtSku = new TextBox();
            txtUnit = new TextBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            txtProductName = new TextBox();
            txtSupplierId = new TextBox();
            txtReorderLevel = new TextBox();
            txtStockQty = new TextBox();
            txtSalePrice = new TextBox();
            grpProducts = new GroupBox();
            txtProductId = new TextBox();
            cboSupplier = new ComboBox();
            txtPurchasePrice = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            grpProducts.SuspendLayout();
            SuspendLayout();
            // 
            // dgvProducts
            // 
            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProducts.Location = new Point(0, 332);
            dgvProducts.Name = "dgvProducts";
            dgvProducts.ReadOnly = true;
            dgvProducts.RowHeadersWidth = 51;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.Size = new Size(929, 118);
            dgvProducts.TabIndex = 0;
            dgvProducts.CellClick += dgvProducts_CellClick;
            // 
            // txtSku
            // 
            txtSku.Location = new Point(67, 38);
            txtSku.Name = "txtSku";
            txtSku.Size = new Size(125, 27);
            txtSku.TabIndex = 1;
            txtSku.TextChanged += txtSku_TextChanged;
            // 
            // txtUnit
            // 
            txtUnit.Location = new Point(67, 113);
            txtUnit.Name = "txtUnit";
            txtUnit.Size = new Size(125, 27);
            txtUnit.TabIndex = 3;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(87, 251);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(71, 27);
            btnAdd.TabIndex = 9;
            btnAdd.Text = "Thêm";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(202, 249);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(77, 30);
            btnUpdate.TabIndex = 10;
            btnUpdate.Text = "Cập nhật";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(329, 249);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(80, 32);
            btnDelete.TabIndex = 11;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(471, 249);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(80, 27);
            btnClear.TabIndex = 12;
            btnClear.Text = "Làm mới";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // txtProductName
            // 
            txtProductName.Location = new Point(67, 71);
            txtProductName.Name = "txtProductName";
            txtProductName.Size = new Size(125, 27);
            txtProductName.TabIndex = 2;
            // 
            // txtSupplierId
            // 
            txtSupplierId.Location = new Point(231, 143);
            txtSupplierId.Name = "txtSupplierId";
            txtSupplierId.Size = new Size(125, 27);
            txtSupplierId.TabIndex = 8;
            // 
            // txtReorderLevel
            // 
            txtReorderLevel.Location = new Point(231, 85);
            txtReorderLevel.Name = "txtReorderLevel";
            txtReorderLevel.Size = new Size(125, 27);
            txtReorderLevel.TabIndex = 7;
            // 
            // txtStockQty
            // 
            txtStockQty.Location = new Point(67, 208);
            txtStockQty.Name = "txtStockQty";
            txtStockQty.Size = new Size(125, 27);
            txtStockQty.TabIndex = 5;
            // 
            // txtSalePrice
            // 
            txtSalePrice.Location = new Point(231, 38);
            txtSalePrice.Name = "txtSalePrice";
            txtSalePrice.Size = new Size(125, 27);
            txtSalePrice.TabIndex = 6;
            // 
            // grpProducts
            // 
            grpProducts.Controls.Add(txtProductId);
            grpProducts.Controls.Add(cboSupplier);
            grpProducts.Controls.Add(txtPurchasePrice);
            grpProducts.Controls.Add(txtReorderLevel);
            grpProducts.Controls.Add(btnClear);
            grpProducts.Controls.Add(txtSupplierId);
            grpProducts.Controls.Add(txtSalePrice);
            grpProducts.Controls.Add(txtSku);
            grpProducts.Controls.Add(btnUpdate);
            grpProducts.Controls.Add(btnDelete);
            grpProducts.Controls.Add(txtStockQty);
            grpProducts.Controls.Add(txtProductName);
            grpProducts.Controls.Add(btnAdd);
            grpProducts.Controls.Add(txtUnit);
            grpProducts.Location = new Point(0, 12);
            grpProducts.Name = "grpProducts";
            grpProducts.Size = new Size(788, 314);
            grpProducts.TabIndex = 19;
            grpProducts.TabStop = false;
            grpProducts.Text = "Quản lý sản phẩm";
            grpProducts.Enter += grpProducts_Enter;
            // 
            // txtProductId
            // 
            txtProductId.Location = new Point(409, 113);
            txtProductId.Name = "txtProductId";
            txtProductId.ReadOnly = true;
            txtProductId.Size = new Size(125, 27);
            txtProductId.TabIndex = 20;
            // 
            // cboSupplier
            // 
            cboSupplier.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSupplier.FormattingEnabled = true;
            cboSupplier.ItemHeight = 20;
            cboSupplier.Location = new Point(231, 187);
            cboSupplier.Name = "cboSupplier";
            cboSupplier.Size = new Size(151, 28);
            cboSupplier.TabIndex = 19;
            cboSupplier.SelectedIndexChanged += cboSupplier_SelectedIndexChanged;
            // 
            // txtPurchasePrice
            // 
            txtPurchasePrice.Location = new Point(67, 159);
            txtPurchasePrice.Name = "txtPurchasePrice";
            txtPurchasePrice.Size = new Size(125, 27);
            txtPurchasePrice.TabIndex = 4;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(932, 450);
            Controls.Add(grpProducts);
            Controls.Add(dgvProducts);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            grpProducts.ResumeLayout(false);
            grpProducts.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvProducts;
        private TextBox txtSku;
        private TextBox txtUnit;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private TextBox txtProductName;
        private TextBox txtSupplierId;
        private TextBox txtReorderLevel;
        private TextBox txtStockQty;
        private TextBox txtSalePrice;
        private GroupBox grpProducts;
        private TextBox txtPurchasePrice;
        private ComboBox cboSupplier;
        private TextBox txtProductId;
    }
}
