using WatchStorage.Winforms.Models;
using WatchStorage.Winforms.Services;

namespace WatchStorage.Winforms;

public partial class OrderForm : Form
{
    private readonly ApiClient _apiClient;
    private List<CustomerDto> _customers = [];
    private List<ProductDto> _products = [];
    private readonly BindingSource _orderItemsSource = new();
    private readonly TextBox txtOrderSearch;
    private readonly Button btnOrderSearch;
    private readonly Button btnCancelOrder;
    private readonly Label lblOrderStatus;
    private readonly Label lblStatus;
    private bool _isLoading;

    public OrderForm(ApiClient apiClient)
    {
        InitializeComponent();
        _apiClient = apiClient;
        _orderItemsSource.DataSource = new List<OrderItemCreateModel>();
        dgvOrderItems.DataSource = _orderItemsSource;

        txtOrderSearch = new TextBox { Location = new Point(12, 12), Size = new Size(200, 23), PlaceholderText = "Search orders..." };
        btnOrderSearch = new Button { Location = new Point(218, 11), Size = new Size(55, 24), Text = "Search", UseVisualStyleBackColor = true };
        btnCancelOrder = new Button { Location = new Point(440, 524), Size = new Size(80, 34), Text = "Cancel", UseVisualStyleBackColor = true };
        lblOrderStatus = new Label { Location = new Point(12, 528), Size = new Size(200, 20), Text = "" };
        lblStatus = new Label { Location = new Point(12, 550), Size = new Size(760, 20), Text = "Ready" };

        btnOrderSearch.Click += btnOrderSearch_Click;
        txtOrderSearch.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) btnOrderSearch_Click(s!, e); };
        btnCancelOrder.Click += btnCancelOrder_Click;

        Controls.Add(txtOrderSearch);
        Controls.Add(btnOrderSearch);
        Controls.Add(btnCancelOrder);
        Controls.Add(lblOrderStatus);
        Controls.Add(lblStatus);

        ClientSize = new Size(784, 580);
    }

    private async void OrderForm_Load(object sender, EventArgs e)
    {
        await LoadLookupsAsync();
        await LoadOrdersAsync();
    }

    private async Task LoadLookupsAsync()
    {
        try
        {
            _customers = await _apiClient.GetCustomersAsync();
            cboCustomer.DataSource = _customers;
            cboCustomer.DisplayMember = nameof(CustomerDto.DisplayText);
            cboCustomer.ValueMember = nameof(CustomerDto.CustomerId);
        }
        catch (Exception ex)
        {
            ShowError($"Cannot load customers. {ex.Message}");
        }

        try
        {
            _products = await _apiClient.GetProductsAsync();
            cboProduct.DataSource = _products;
            cboProduct.DisplayMember = nameof(ProductDto.DisplayText);
            cboProduct.ValueMember = nameof(ProductDto.ProductId);

            if (_products.Count > 0)
            {
                txtOrderUnitPrice.Text = _products[0].UnitPrice.ToString();
            }
            else
            {
                ShowError("No products found. Please create products first.");
            }
        }
        catch (Exception ex)
        {
            ShowError($"Cannot load products. {ex.Message}");
        }
    }

    private async Task LoadOrdersAsync()
    {
        SetLoading(true);
        try
        {
            var orders = await _apiClient.GetOrdersAsync(txtOrderSearch.Text.Trim());
            dgvOrders.DataSource = orders;
            lblStatus.Text = $"Loaded {orders.Count} order(s).";
        }
        catch (Exception ex)
        {
            ShowError(ex.Message);
            lblStatus.Text = "Load failed.";
        }
        finally
        {
            SetLoading(false);
        }
    }

    private async void btnOrderSearch_Click(object sender, EventArgs e)
    {
        await LoadOrdersAsync();
    }

    private void btnAddItem_Click(object sender, EventArgs e)
    {
        if (cboProduct.SelectedValue is not int productId)
        {
            ShowError("Please select a product.");
            return;
        }

        if (!int.TryParse(txtQuantity.Text, out var quantity) || quantity <= 0)
        {
            ShowError("Quantity must be > 0.");
            return;
        }

        if (!decimal.TryParse(txtOrderUnitPrice.Text, out var unitPrice) || unitPrice < 0)
        {
            ShowError("Unit price must be >= 0.");
            return;
        }

        var selectedProduct = _products.FirstOrDefault(p => p.ProductId == productId);
        if (selectedProduct != null && quantity > selectedProduct.StockQuantity)
        {
            var confirm = MessageBox.Show(
                $"Only {selectedProduct.StockQuantity} in stock. Add anyway?",
                "Low Stock",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );
            if (confirm != DialogResult.Yes)
                return;
        }

        var items = (List<OrderItemCreateModel>)_orderItemsSource.DataSource!;
        items.Add(new OrderItemCreateModel
        {
            ProductId = productId,
            Quantity = quantity,
            UnitPrice = unitPrice
        });
        _orderItemsSource.ResetBindings(false);
        lblStatus.Text = $"Item added. Total items: {items.Count}.";
    }

    private void cboProduct_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (cboProduct.SelectedItem is ProductDto product)
        {
            txtOrderUnitPrice.Text = product.UnitPrice.ToString();
        }
    }

    private void btnClearItems_Click(object sender, EventArgs e)
    {
        var items = (List<OrderItemCreateModel>)_orderItemsSource.DataSource!;
        items.Clear();
        _orderItemsSource.ResetBindings(false);
        lblStatus.Text = "Item list cleared.";
    }

    private async void btnCreateOrder_Click(object sender, EventArgs e)
    {
        if (cboCustomer.SelectedValue is not int customerId)
        {
            ShowError("Please select a customer.");
            return;
        }

        if (string.IsNullOrWhiteSpace(txtOrderCode.Text))
        {
            ShowError("Order code is required.");
            return;
        }

        var items = (List<OrderItemCreateModel>)_orderItemsSource.DataSource!;
        if (items.Count == 0)
        {
            ShowError("Please add at least one item.");
            return;
        }

        SetLoading(true);
        try
        {
            await _apiClient.CreateOrderAsync(
                txtOrderCode.Text.Trim(),
                customerId,
                dtpOrderDate.Value,
                txtOrderNote.Text.Trim(),
                items);

            items.Clear();
            _orderItemsSource.ResetBindings(false);
            txtOrderCode.Clear();
            txtOrderNote.Clear();
            await LoadOrdersAsync();
            lblStatus.Text = "Order created successfully.";
        }
        catch (Exception ex)
        {
            ShowError(ex.Message);
        }
        finally
        {
            SetLoading(false);
        }
    }

    private async void btnCancelOrder_Click(object sender, EventArgs e)
    {
        if (!int.TryParse(txtOrderId.Text, out var orderId))
        {
            ShowError("Select an order from the list.");
            return;
        }

        var confirm = MessageBox.Show(
            $"Cancel Order ID {orderId}? Stock will be restored.",
            "Confirm Cancel",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning
        );
        if (confirm != DialogResult.Yes)
            return;

        SetLoading(true);
        try
        {
            await _apiClient.CancelOrderAsync(orderId);
            await LoadOrdersAsync();
            lblStatus.Text = "Order cancelled successfully.";
        }
        catch (Exception ex)
        {
            ShowError(ex.Message);
        }
        finally
        {
            SetLoading(false);
        }
    }

    private async void btnDeleteOrder_Click(object sender, EventArgs e)
    {
        if (!int.TryParse(txtOrderId.Text, out var orderId))
        {
            ShowError("Select an order from the list.");
            return;
        }

        var confirm = MessageBox.Show(
            $"Permanently delete Order ID {orderId}? Stock will be restored.",
            "Confirm Delete",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning
        );
        if (confirm != DialogResult.Yes)
            return;

        SetLoading(true);
        try
        {
            await _apiClient.DeleteOrderAsync(orderId);
            await LoadOrdersAsync();
            lblStatus.Text = "Order deleted successfully.";
        }
        catch (Exception ex)
        {
            ShowError(ex.Message);
        }
        finally
        {
            SetLoading(false);
        }
    }

    private async void btnReloadOrders_Click(object sender, EventArgs e)
    {
        txtOrderSearch.Clear();
        await LoadOrdersAsync();
    }

    private void dgvOrders_SelectionChanged(object sender, EventArgs e)
    {
        if (dgvOrders.CurrentRow?.DataBoundItem is not OrderDto selected)
        {
            dgvOrderItems.DataSource = null;
            lblOrderStatus.Text = "";
            return;
        }

        txtOrderId.Text = selected.OrderId.ToString();
        lblOrderStatus.Text = $"Status: {selected.OrderStatus}";

        if (selected.Items?.Count > 0)
        {
            dgvOrderItems.DataSource = selected.Items;
        }
        else
        {
            dgvOrderItems.DataSource = null;
        }
    }

    private void SetLoading(bool loading)
    {
        _isLoading = loading;
        Cursor = loading ? Cursors.WaitCursor : Cursors.Default;
        btnCreateOrder.Enabled = !loading;
        btnDeleteOrder.Enabled = !loading;
        btnCancelOrder.Enabled = !loading;
        btnReloadOrders.Enabled = !loading;
        btnOrderSearch.Enabled = !loading;
        btnAddItem.Enabled = !loading;
        btnClearItems.Enabled = !loading;
        dgvOrders.Enabled = !loading;
        dgvOrderItems.Enabled = !loading;
        lblStatus.Text = loading ? "Loading..." : lblStatus.Text;
    }

    private static void ShowError(string message)
    {
        MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
