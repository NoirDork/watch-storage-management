namespace WatchStorage.Winforms;

partial class CustomerForm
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
        dgvCustomers = new DataGridView();
        label1 = new Label();
        txtCustomerId = new TextBox();
        label2 = new Label();
        txtCustomerCode = new TextBox();
        label3 = new Label();
        txtFullName = new TextBox();
        label4 = new Label();
        txtPhone = new TextBox();
        label5 = new Label();
        txtAddressLine = new TextBox();
        btnReload = new Button();
        btnCreate = new Button();
        btnUpdate = new Button();
        btnDelete = new Button();
        ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();
        SuspendLayout();
        // 
        // dgvCustomers
        // 
        dgvCustomers.AllowUserToAddRows = false;
        dgvCustomers.AllowUserToDeleteRows = false;
        dgvCustomers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvCustomers.Location = new Point(12, 42);
        dgvCustomers.MultiSelect = false;
        dgvCustomers.Name = "dgvCustomers";
        dgvCustomers.ReadOnly = true;
        dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvCustomers.Size = new Size(760, 220);
        dgvCustomers.TabIndex = 0;
        dgvCustomers.SelectionChanged += dgvCustomers_SelectionChanged;
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.Location = new Point(12, 280);
        label1.Name = "label1";
        label1.Size = new Size(68, 15);
        label1.TabIndex = 1;
        label1.Text = "CustomerId";
        // 
        // txtCustomerId
        // 
        txtCustomerId.Location = new Point(116, 277);
        txtCustomerId.Name = "txtCustomerId";
        txtCustomerId.Size = new Size(240, 23);
        txtCustomerId.TabIndex = 2;
        // 
        // label2
        // 
        label2.AutoSize = true;
        label2.Location = new Point(12, 309);
        label2.Name = "label2";
        label2.Size = new Size(84, 15);
        label2.TabIndex = 3;
        label2.Text = "CustomerCode";
        // 
        // txtCustomerCode
        // 
        txtCustomerCode.Location = new Point(116, 306);
        txtCustomerCode.Name = "txtCustomerCode";
        txtCustomerCode.Size = new Size(240, 23);
        txtCustomerCode.TabIndex = 4;
        // 
        // label3
        // 
        label3.AutoSize = true;
        label3.Location = new Point(12, 338);
        label3.Name = "label3";
        label3.Size = new Size(57, 15);
        label3.TabIndex = 5;
        label3.Text = "FullName";
        // 
        // txtFullName
        // 
        txtFullName.Location = new Point(116, 335);
        txtFullName.Name = "txtFullName";
        txtFullName.Size = new Size(240, 23);
        txtFullName.TabIndex = 6;
        // 
        // label4
        // 
        label4.AutoSize = true;
        label4.Location = new Point(396, 280);
        label4.Name = "label4";
        label4.Size = new Size(41, 15);
        label4.TabIndex = 7;
        label4.Text = "Phone";
        // 
        // txtPhone
        // 
        txtPhone.Location = new Point(500, 277);
        txtPhone.Name = "txtPhone";
        txtPhone.Size = new Size(240, 23);
        txtPhone.TabIndex = 8;
        // 
        // label5
        // 
        label5.AutoSize = true;
        label5.Location = new Point(396, 309);
        label5.Name = "label5";
        label5.Size = new Size(69, 15);
        label5.TabIndex = 9;
        label5.Text = "AddressLine";
        // 
        // txtAddressLine
        // 
        txtAddressLine.Location = new Point(500, 306);
        txtAddressLine.Name = "txtAddressLine";
        txtAddressLine.Size = new Size(240, 23);
        txtAddressLine.TabIndex = 10;
        // 
        // btnReload
        // 
        btnReload.Location = new Point(396, 349);
        btnReload.Name = "btnReload";
        btnReload.Size = new Size(80, 38);
        btnReload.TabIndex = 11;
        btnReload.Text = "Reload";
        btnReload.UseVisualStyleBackColor = true;
        btnReload.Click += btnReload_Click;
        // 
        // btnCreate
        // 
        btnCreate.Location = new Point(482, 349);
        btnCreate.Name = "btnCreate";
        btnCreate.Size = new Size(80, 38);
        btnCreate.TabIndex = 12;
        btnCreate.Text = "Create";
        btnCreate.UseVisualStyleBackColor = true;
        btnCreate.Click += btnCreate_Click;
        // 
        // btnUpdate
        // 
        btnUpdate.Location = new Point(568, 349);
        btnUpdate.Name = "btnUpdate";
        btnUpdate.Size = new Size(80, 38);
        btnUpdate.TabIndex = 13;
        btnUpdate.Text = "Update";
        btnUpdate.UseVisualStyleBackColor = true;
        btnUpdate.Click += btnUpdate_Click;
        // 
        // btnDelete
        // 
        btnDelete.Location = new Point(654, 349);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(80, 38);
        btnDelete.TabIndex = 14;
        btnDelete.Text = "Delete";
        btnDelete.UseVisualStyleBackColor = true;
        btnDelete.Click += btnDelete_Click;
        // 
        // CustomerForm
        // 
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(784, 409);
        Controls.Add(btnDelete);
        Controls.Add(btnUpdate);
        Controls.Add(btnCreate);
        Controls.Add(btnReload);
        Controls.Add(txtAddressLine);
        Controls.Add(label5);
        Controls.Add(txtPhone);
        Controls.Add(label4);
        Controls.Add(txtFullName);
        Controls.Add(label3);
        Controls.Add(txtCustomerCode);
        Controls.Add(label2);
        Controls.Add(txtCustomerId);
        Controls.Add(label1);
        Controls.Add(dgvCustomers);
        Name = "CustomerForm";
        Text = "Customers";
        Load += CustomerForm_Load;
        ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DataGridView dgvCustomers;
    private Label label1;
    private TextBox txtCustomerId;
    private Label label2;
    private TextBox txtCustomerCode;
    private Label label3;
    private TextBox txtFullName;
    private Label label4;
    private TextBox txtPhone;
    private Label label5;
    private TextBox txtAddressLine;
    private Button btnReload;
    private Button btnCreate;
    private Button btnUpdate;
    private Button btnDelete;
}
