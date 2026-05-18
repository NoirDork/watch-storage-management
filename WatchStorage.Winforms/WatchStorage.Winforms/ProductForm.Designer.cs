namespace WatchStorage.Winforms;

partial class ProductForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        dgvProducts = new DataGridView();
        label1 = new Label();
        label2 = new Label();
        label3 = new Label();
        label4 = new Label();
        label5 = new Label();
        txtProductId = new TextBox();
        txtProductCode = new TextBox();
        txtProductName = new TextBox();
        txtUnit = new TextBox();
        txtUnitPrice = new TextBox();
        txtStockQuantity = new TextBox();
        label6 = new Label();
        btnReload = new Button();
        btnCreate = new Button();
        btnUpdate = new Button();
        btnDelete = new Button();
        ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
        SuspendLayout();
        // 
        // dgvProducts
        // 
        dgvProducts.AllowUserToAddRows = false;
        dgvProducts.AllowUserToDeleteRows = false;
        dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvProducts.Location = new Point(12, 42);
        dgvProducts.MultiSelect = false;
        dgvProducts.Name = "dgvProducts";
        dgvProducts.ReadOnly = true;
        dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvProducts.Size = new Size(760, 220);
        dgvProducts.TabIndex = 0;
        dgvProducts.SelectionChanged += dgvProducts_SelectionChanged;
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.Location = new Point(12, 280);
        label1.Name = "label1";
        label1.Size = new Size(60, 15);
        label1.TabIndex = 1;
        label1.Text = "Product Id";
        // 
        // label2
        // 
        label2.AutoSize = true;
        label2.Location = new Point(12, 309);
        label2.Name = "label2";
        label2.Size = new Size(77, 15);
        label2.TabIndex = 2;
        label2.Text = "Product Code";
        // 
        // label3
        // 
        label3.AutoSize = true;
        label3.Location = new Point(12, 338);
        label3.Name = "label3";
        label3.Size = new Size(81, 15);
        label3.TabIndex = 3;
        label3.Text = "Product Name";
        // 
        // label4
        // 
        label4.AutoSize = true;
        label4.Location = new Point(12, 367);
        label4.Name = "label4";
        label4.Size = new Size(29, 15);
        label4.TabIndex = 4;
        label4.Text = "Unit";
        // 
        // label5
        // 
        label5.AutoSize = true;
        label5.Location = new Point(396, 280);
        label5.Name = "label5";
        label5.Size = new Size(54, 15);
        label5.TabIndex = 5;
        label5.Text = "Unit Price";
        // 
        // txtProductId
        // 
        txtProductId.Location = new Point(116, 277);
        txtProductId.Name = "txtProductId";
        txtProductId.Size = new Size(240, 23);
        txtProductId.TabIndex = 6;
        // 
        // txtProductCode
        // 
        txtProductCode.Location = new Point(116, 306);
        txtProductCode.Name = "txtProductCode";
        txtProductCode.Size = new Size(240, 23);
        txtProductCode.TabIndex = 7;
        // 
        // txtProductName
        // 
        txtProductName.Location = new Point(116, 335);
        txtProductName.Name = "txtProductName";
        txtProductName.Size = new Size(240, 23);
        txtProductName.TabIndex = 8;
        // 
        // txtUnit
        // 
        txtUnit.Location = new Point(116, 364);
        txtUnit.Name = "txtUnit";
        txtUnit.Size = new Size(240, 23);
        txtUnit.TabIndex = 9;
        // 
        // txtUnitPrice
        // 
        txtUnitPrice.Location = new Point(500, 277);
        txtUnitPrice.Name = "txtUnitPrice";
        txtUnitPrice.Size = new Size(240, 23);
        txtUnitPrice.TabIndex = 10;
        // 
        // txtStockQuantity
        // 
        txtStockQuantity.Location = new Point(500, 306);
        txtStockQuantity.Name = "txtStockQuantity";
        txtStockQuantity.Size = new Size(240, 23);
        txtStockQuantity.TabIndex = 11;
        // 
        // label6
        // 
        label6.AutoSize = true;
        label6.Location = new Point(396, 309);
        label6.Name = "label6";
        label6.Size = new Size(81, 15);
        label6.TabIndex = 12;
        label6.Text = "Stock Quantity";
        // 
        // btnReload
        // 
        btnReload.Location = new Point(396, 349);
        btnReload.Name = "btnReload";
        btnReload.Size = new Size(80, 38);
        btnReload.TabIndex = 13;
        btnReload.Text = "Reload";
        btnReload.UseVisualStyleBackColor = true;
        btnReload.Click += btnReload_Click;
        // 
        // btnCreate
        // 
        btnCreate.Location = new Point(482, 349);
        btnCreate.Name = "btnCreate";
        btnCreate.Size = new Size(80, 38);
        btnCreate.TabIndex = 14;
        btnCreate.Text = "Create";
        btnCreate.UseVisualStyleBackColor = true;
        btnCreate.Click += btnCreate_Click;
        // 
        // btnUpdate
        // 
        btnUpdate.Location = new Point(568, 349);
        btnUpdate.Name = "btnUpdate";
        btnUpdate.Size = new Size(80, 38);
        btnUpdate.TabIndex = 15;
        btnUpdate.Text = "Update";
        btnUpdate.UseVisualStyleBackColor = true;
        btnUpdate.Click += btnUpdate_Click;
        // 
        // btnDelete
        // 
        btnDelete.Location = new Point(654, 349);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(80, 38);
        btnDelete.TabIndex = 16;
        btnDelete.Text = "Delete";
        btnDelete.UseVisualStyleBackColor = true;
        btnDelete.Click += btnDelete_Click;
        // 
        // ProductForm
        // 
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(784, 409);
        Controls.Add(btnDelete);
        Controls.Add(btnUpdate);
        Controls.Add(btnCreate);
        Controls.Add(btnReload);
        Controls.Add(label6);
        Controls.Add(txtStockQuantity);
        Controls.Add(txtUnitPrice);
        Controls.Add(txtUnit);
        Controls.Add(txtProductName);
        Controls.Add(txtProductCode);
        Controls.Add(txtProductId);
        Controls.Add(label5);
        Controls.Add(label4);
        Controls.Add(label3);
        Controls.Add(label2);
        Controls.Add(label1);
        Controls.Add(dgvProducts);
        Name = "ProductForm";
        Text = "Products";
        Load += ProductForm_Load;
        ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DataGridView dgvProducts;
    private Label label1;
    private Label label2;
    private Label label3;
    private Label label4;
    private Label label5;
    private TextBox txtProductId;
    private TextBox txtProductCode;
    private TextBox txtProductName;
    private TextBox txtUnit;
    private TextBox txtUnitPrice;
    private TextBox txtStockQuantity;
    private Label label6;
    private Button btnReload;
    private Button btnCreate;
    private Button btnUpdate;
    private Button btnDelete;
}
