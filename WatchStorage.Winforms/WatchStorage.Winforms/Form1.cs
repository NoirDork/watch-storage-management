namespace WatchStorage.Winforms
{
    public partial class Form1 : Form
    {
        private readonly Services.ApiClient _apiClient;

        public Form1()
        {
            InitializeComponent();
            _apiClient = new Services.ApiClient("http://localhost:5057");
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            using var form = new ProductForm(_apiClient);
            form.ShowDialog(this);
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            using var form = new CustomerForm(_apiClient);
            form.ShowDialog(this);
        }

        private void btnOrders_Click(object sender, EventArgs e)
        {
            using var form = new OrderForm(_apiClient);
            form.ShowDialog(this);
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            using var form = new DashboardForm(_apiClient);
            form.ShowDialog(this);
        }
    }
}
