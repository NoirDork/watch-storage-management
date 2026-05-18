namespace WatchStorage.Winforms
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
            btnProducts = new Button();
            btnCustomers = new Button();
            btnOrders = new Button();
            btnDashboard = new Button();
            SuspendLayout();
            // 
            // btnProducts
            // 
            btnProducts.Location = new Point(40, 27);
            btnProducts.Name = "btnProducts";
            btnProducts.Size = new Size(220, 42);
            btnProducts.TabIndex = 0;
            btnProducts.Text = "Manage Products";
            btnProducts.UseVisualStyleBackColor = true;
            btnProducts.Click += btnProducts_Click;
            // 
            // btnCustomers
            // 
            btnCustomers.Location = new Point(40, 75);
            btnCustomers.Name = "btnCustomers";
            btnCustomers.Size = new Size(220, 42);
            btnCustomers.TabIndex = 1;
            btnCustomers.Text = "Manage Customers";
            btnCustomers.UseVisualStyleBackColor = true;
            btnCustomers.Click += btnCustomers_Click;
            // 
            // btnOrders
            // 
            btnOrders.Location = new Point(40, 123);
            btnOrders.Name = "btnOrders";
            btnOrders.Size = new Size(220, 42);
            btnOrders.TabIndex = 2;
            btnOrders.Text = "Manage Orders";
            btnOrders.UseVisualStyleBackColor = true;
            btnOrders.Click += btnOrders_Click;
            // 
            // btnDashboard
            // 
            btnDashboard.Location = new Point(40, 171);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(220, 42);
            btnDashboard.TabIndex = 3;
            btnDashboard.Text = "Dashboard";
            btnDashboard.UseVisualStyleBackColor = true;
            btnDashboard.Click += btnDashboard_Click;
            // 
            // Form1
            // 
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(310, 240);
            Controls.Add(btnDashboard);
            Controls.Add(btnOrders);
            Controls.Add(btnCustomers);
            Controls.Add(btnProducts);
            Name = "Form1";
            Text = "Watch Storage Client";
            ResumeLayout(false);
        }

        #endregion

        private Button btnProducts;
        private Button btnCustomers;
        private Button btnOrders;
        private Button btnDashboard;
    }
}
