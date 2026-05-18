namespace WatchStorage.Winforms;

partial class OrderForm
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
        dgvOrders = new DataGridView();
        dgvOrderItems = new DataGridView();
        label1 = new Label();
        txtOrderId = new TextBox();
        label2 = new Label();
        txtOrderCode = new TextBox();
        label3 = new Label();
        cboCustomer = new ComboBox();
        label4 = new Label();
        dtpOrderDate = new DateTimePicker();
        label5 = new Label();
        txtOrderNote = new TextBox();
        label6 = new Label();
        cboProduct = new ComboBox();
        label7 = new Label();
        txtQuantity = new TextBox();
        label8 = new Label();
        txtOrderUnitPrice = new TextBox();
        btnAddItem = new Button();
        btnClearItems = new Button();
        btnCreateOrder = new Button();
        btnDeleteOrder = new Button();
        btnReloadOrders = new Button();
        ((System.ComponentModel.ISupportInitialize)dgvOrders).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvOrderItems).BeginInit();
        SuspendLayout();
        // 
        // dgvOrders
        // 
        dgvOrders.AllowUserToAddRows = false;
        dgvOrders.AllowUserToDeleteRows = false;
        dgvOrders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvOrders.Location = new Point(12, 42);
        dgvOrders.MultiSelect = false;
        dgvOrders.Name = "dgvOrders";
        dgvOrders.ReadOnly = true;
        dgvOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvOrders.Size = new Size(760, 180);
        dgvOrders.TabIndex = 0;
        dgvOrders.SelectionChanged += dgvOrders_SelectionChanged;
        // 
        // dgvOrderItems
        // 
        dgvOrderItems.AllowUserToAddRows = false;
        dgvOrderItems.AllowUserToDeleteRows = false;
        dgvOrderItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvOrderItems.Location = new Point(12, 348);
        dgvOrderItems.Name = "dgvOrderItems";
        dgvOrderItems.ReadOnly = true;
        dgvOrderItems.Size = new Size(760, 170);
        dgvOrderItems.TabIndex = 1;
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.Location = new Point(12, 236);
        label1.Name = "label1";
        label1.Size = new Size(46, 15);
        label1.TabIndex = 2;
        label1.Text = "OrderId";
        // 
        // txtOrderId
        // 
        txtOrderId.Location = new Point(82, 233);
        txtOrderId.Name = "txtOrderId";
        txtOrderId.Size = new Size(120, 23);
        txtOrderId.TabIndex = 3;
        // 
        // label2
        // 
        label2.Location = new Point(220, 236);
        label2.Name = "label2";
        label2.Size = new Size(63, 15);
        label2.TabIndex = 4;
        label2.Text = "OrderCode";
        // 
        // txtOrderCode
        // 
        txtOrderCode.Location = new Point(299, 233);
        txtOrderCode.Name = "txtOrderCode";
        txtOrderCode.Size = new Size(160, 23);
        txtOrderCode.TabIndex = 5;
        // 
        // label3
        // 
        label3.Location = new Point(480, 236);
        label3.Name = "label3";
        label3.Size = new Size(56, 15);
        label3.TabIndex = 6;
        label3.Text = "Customer";
        // 
        // cboCustomer
        // 
        cboCustomer.DropDownStyle = ComboBoxStyle.DropDownList;
        cboCustomer.FormattingEnabled = true;
        cboCustomer.Location = new Point(552, 233);
        cboCustomer.Name = "cboCustomer";
        cboCustomer.Size = new Size(220, 23);
        cboCustomer.TabIndex = 7;
        // 
        // label4
        // 
        label4.AutoSize = true;
        label4.Location = new Point(12, 268);
        label4.Name = "label4";
        label4.Size = new Size(61, 15);
        label4.TabIndex = 8;
        label4.Text = "OrderDate";
        // 
        // dtpOrderDate
        // 
        dtpOrderDate.Location = new Point(82, 262);
        dtpOrderDate.Name = "dtpOrderDate";
        dtpOrderDate.Size = new Size(240, 23);
        dtpOrderDate.TabIndex = 9;
        // 
        // label5
        // 
        label5.Location = new Point(344, 268);
        label5.Name = "label5";
        label5.Size = new Size(33, 15);
        label5.TabIndex = 10;
        label5.Text = "Note";
        // 
        // txtOrderNote
        // 
        txtOrderNote.Location = new Point(390, 262);
        txtOrderNote.Name = "txtOrderNote";
        txtOrderNote.Size = new Size(382, 23);
        txtOrderNote.TabIndex = 11;
        // 
        // label6
        // 
        label6.AutoSize = true;
        label6.Location = new Point(12, 303);
        label6.Name = "label6";
        label6.Size = new Size(49, 15);
        label6.TabIndex = 12;
        label6.Text = "Product";
        // 
        // cboProduct
        // 
        cboProduct.DropDownStyle = ComboBoxStyle.DropDownList;
        cboProduct.FormattingEnabled = true;
        cboProduct.Location = new Point(82, 300);
        cboProduct.Name = "cboProduct";
        cboProduct.Size = new Size(240, 23);
        cboProduct.TabIndex = 13;
        cboProduct.SelectedIndexChanged += cboProduct_SelectedIndexChanged;
        // 
        // label7
        // 
        label7.Location = new Point(344, 303);
        label7.Name = "label7";
        label7.Size = new Size(53, 15);
        label7.TabIndex = 14;
        label7.Text = "Quantity";
        // 
        // txtQuantity
        // 
        txtQuantity.Location = new Point(405, 300);
        txtQuantity.Name = "txtQuantity";
        txtQuantity.Size = new Size(80, 23);
        txtQuantity.TabIndex = 15;
        // 
        // label8
        // 
        label8.Location = new Point(502, 303);
        label8.Name = "label8";
        label8.Size = new Size(54, 15);
        label8.TabIndex = 16;
        label8.Text = "Unit Price";
        // 
        // txtOrderUnitPrice
        // 
        txtOrderUnitPrice.Location = new Point(564, 300);
        txtOrderUnitPrice.Name = "txtOrderUnitPrice";
        txtOrderUnitPrice.Size = new Size(80, 23);
        txtOrderUnitPrice.TabIndex = 17;
        // 
        // btnAddItem
        // 
        btnAddItem.Location = new Point(655, 296);
        btnAddItem.Name = "btnAddItem";
        btnAddItem.Size = new Size(55, 30);
        btnAddItem.TabIndex = 18;
        btnAddItem.Text = "Add";
        btnAddItem.UseVisualStyleBackColor = true;
        btnAddItem.Click += btnAddItem_Click;
        // 
        // btnClearItems
        // 
        btnClearItems.Location = new Point(717, 296);
        btnClearItems.Name = "btnClearItems";
        btnClearItems.Size = new Size(55, 30);
        btnClearItems.TabIndex = 19;
        btnClearItems.Text = "Clear";
        btnClearItems.UseVisualStyleBackColor = true;
        btnClearItems.Click += btnClearItems_Click;
        // 
        // btnCreateOrder
        // 
        btnCreateOrder.Location = new Point(528, 524);
        btnCreateOrder.Name = "btnCreateOrder";
        btnCreateOrder.Size = new Size(80, 34);
        btnCreateOrder.TabIndex = 20;
        btnCreateOrder.Text = "Create";
        btnCreateOrder.UseVisualStyleBackColor = true;
        btnCreateOrder.Click += btnCreateOrder_Click;
        // 
        // btnDeleteOrder
        // 
        btnDeleteOrder.Location = new Point(614, 524);
        btnDeleteOrder.Name = "btnDeleteOrder";
        btnDeleteOrder.Size = new Size(80, 34);
        btnDeleteOrder.TabIndex = 21;
        btnDeleteOrder.Text = "Delete";
        btnDeleteOrder.UseVisualStyleBackColor = true;
        btnDeleteOrder.Click += btnDeleteOrder_Click;
        // 
        // btnReloadOrders
        // 
        btnReloadOrders.Location = new Point(700, 524);
        btnReloadOrders.Name = "btnReloadOrders";
        btnReloadOrders.Size = new Size(72, 34);
        btnReloadOrders.TabIndex = 22;
        btnReloadOrders.Text = "Reload";
        btnReloadOrders.UseVisualStyleBackColor = true;
        btnReloadOrders.Click += btnReloadOrders_Click;
        // 
        // OrderForm
        // 
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(784, 580);
        Controls.Add(btnReloadOrders);
        Controls.Add(btnDeleteOrder);
        Controls.Add(btnCreateOrder);
        Controls.Add(btnClearItems);
        Controls.Add(btnAddItem);
        Controls.Add(txtOrderUnitPrice);
        Controls.Add(label8);
        Controls.Add(txtQuantity);
        Controls.Add(label7);
        Controls.Add(cboProduct);
        Controls.Add(label6);
        Controls.Add(txtOrderNote);
        Controls.Add(label5);
        Controls.Add(dtpOrderDate);
        Controls.Add(label4);
        Controls.Add(cboCustomer);
        Controls.Add(label3);
        Controls.Add(txtOrderCode);
        Controls.Add(label2);
        Controls.Add(txtOrderId);
        Controls.Add(label1);
        Controls.Add(dgvOrderItems);
        Controls.Add(dgvOrders);
        Name = "OrderForm";
        Text = "Orders";
        Load += OrderForm_Load;
        ((System.ComponentModel.ISupportInitialize)dgvOrders).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvOrderItems).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DataGridView dgvOrders;
    private DataGridView dgvOrderItems;
    private Label label1;
    private TextBox txtOrderId;
    private Label label2;
    private TextBox txtOrderCode;
    private Label label3;
    private ComboBox cboCustomer;
    private Label label4;
    private DateTimePicker dtpOrderDate;
    private Label label5;
    private TextBox txtOrderNote;
    private Label label6;
    private ComboBox cboProduct;
    private Label label7;
    private TextBox txtQuantity;
    private Label label8;
    private TextBox txtOrderUnitPrice;
    private Button btnAddItem;
    private Button btnClearItems;
    private Button btnCreateOrder;
    private Button btnDeleteOrder;
    private Button btnReloadOrders;
}
