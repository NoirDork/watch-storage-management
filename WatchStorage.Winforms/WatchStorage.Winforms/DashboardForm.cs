using WatchStorage.Winforms.Services;

namespace WatchStorage.Winforms;

public partial class DashboardForm : Form
{
    private readonly ApiClient _apiClient;
    private readonly DataGridView dgvBestSellers;
    private readonly DataGridView dgvLowStock;
    private readonly Label lblRevenue;
    private readonly Label lblTotalOrders;
    private readonly Label lblCompletedOrders;
    private readonly Label lblCancelledOrders;
    private readonly Label lblTotalProducts;
    private readonly Label lblTotalCustomers;
    private readonly Label lblStatus;
    private readonly DateTimePicker dtpFrom;
    private readonly DateTimePicker dtpTo;
    private readonly Button btnRefresh;
    private bool _isLoading;

    public DashboardForm(ApiClient apiClient)
    {
        _apiClient = apiClient;
        Text = "Dashboard";
        Size = new Size(900, 650);
        StartPosition = FormStartPosition.CenterParent;

        var mainLabel = new Label { Text = "Dashboard", Font = new Font("Segoe UI", 16, FontStyle.Bold), Location = new Point(12, 9), Size = new Size(300, 30) };

        var filterLabel = new Label { Text = "From:", Location = new Point(12, 50), Size = new Size(40, 23) };
        dtpFrom = new DateTimePicker { Location = new Point(55, 47), Size = new Size(200, 23), Value = DateTime.UtcNow.AddMonths(-1) };
        var toLabel = new Label { Text = "To:", Location = new Point(270, 50), Size = new Size(30, 23) };
        dtpTo = new DateTimePicker { Location = new Point(295, 47), Size = new Size(200, 23), Value = DateTime.UtcNow };
        btnRefresh = new Button { Location = new Point(510, 46), Size = new Size(80, 25), Text = "Refresh", UseVisualStyleBackColor = true };

        var statsGroup = new GroupBox { Text = "Overview", Location = new Point(12, 80), Size = new Size(860, 100) };
        lblRevenue = new Label { Location = new Point(15, 25), Size = new Size(200, 20), Text = "Revenue: -" };
        lblTotalOrders = new Label { Location = new Point(15, 50), Size = new Size(200, 20), Text = "Total Orders: -" };
        lblCompletedOrders = new Label { Location = new Point(250, 25), Size = new Size(200, 20), Text = "Completed: -" };
        lblCancelledOrders = new Label { Location = new Point(250, 50), Size = new Size(200, 20), Text = "Cancelled: -" };
        lblTotalProducts = new Label { Location = new Point(500, 25), Size = new Size(200, 20), Text = "Products: -" };
        lblTotalCustomers = new Label { Location = new Point(500, 50), Size = new Size(200, 20), Text = "Customers: -" };
        statsGroup.Controls.AddRange([lblRevenue, lblTotalOrders, lblCompletedOrders, lblCancelledOrders, lblTotalProducts, lblTotalCustomers]);

        var bestSellerGroup = new GroupBox { Text = "Best Selling Products", Location = new Point(12, 190), Size = new Size(430, 280) };
        dgvBestSellers = new DataGridView
        {
            Location = new Point(10, 20),
            Size = new Size(410, 250),
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };
        bestSellerGroup.Controls.Add(dgvBestSellers);

        var lowStockGroup = new GroupBox { Text = "Low Stock Products (≤ 10)", Location = new Point(450, 190), Size = new Size(420, 280) };
        dgvLowStock = new DataGridView
        {
            Location = new Point(10, 20),
            Size = new Size(400, 250),
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };
        lowStockGroup.Controls.Add(dgvLowStock);

        lblStatus = new Label { Location = new Point(12, 480), Size = new Size(860, 20), Text = "Ready" };

        Load += DashboardForm_Load;
        btnRefresh.Click += btnRefresh_Click;

        Controls.AddRange([mainLabel, filterLabel, dtpFrom, toLabel, dtpTo, btnRefresh, statsGroup, bestSellerGroup, lowStockGroup, lblStatus]);
    }

    private async void DashboardForm_Load(object sender, EventArgs e)
    {
        await LoadDashboardAsync();
    }

    private async void btnRefresh_Click(object sender, EventArgs e)
    {
        await LoadDashboardAsync();
    }

    private async Task LoadDashboardAsync()
    {
        SetLoading(true);
        try
        {
            var dashboard = await _apiClient.GetDashboardAsync(dtpFrom.Value, dtpTo.Value);

            lblRevenue.Text = $"Revenue: {dashboard.TotalRevenue:N2}";
            lblTotalOrders.Text = $"Total Orders: {dashboard.TotalOrders}";
            lblCompletedOrders.Text = $"Completed: {dashboard.CompletedOrders}";
            lblCancelledOrders.Text = $"Cancelled: {dashboard.CancelledOrders}";
            lblTotalProducts.Text = $"Products: {dashboard.TotalProducts}";
            lblTotalCustomers.Text = $"Customers: {dashboard.TotalCustomers}";

            dgvBestSellers.DataSource = dashboard.BestSellingProducts;
            dgvLowStock.DataSource = dashboard.LowStockProducts;

            lblStatus.Text = $"Dashboard updated. Period: {dtpFrom.Value:yyyy-MM-dd} to {dtpTo.Value:yyyy-MM-dd}";
        }
        catch (Exception ex)
        {
            ShowError(ex.Message);
            lblStatus.Text = "Failed to load dashboard.";
        }
        finally
        {
            SetLoading(false);
        }
    }

    private void SetLoading(bool loading)
    {
        _isLoading = loading;
        Cursor = loading ? Cursors.WaitCursor : Cursors.Default;
        btnRefresh.Enabled = !loading;
        lblStatus.Text = loading ? "Loading..." : lblStatus.Text;
    }

    private static void ShowError(string message)
    {
        MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
