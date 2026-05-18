using WatchStorage.Winforms.Models;
using WatchStorage.Winforms.Services;

namespace WatchStorage.Winforms;

public partial class ProductForm : Form
{
    private readonly ApiClient _apiClient;
    private readonly TextBox txtSearch;
    private readonly Button btnSearch;
    private readonly Label lblStatus;
    private bool _isLoading;

    public ProductForm(ApiClient apiClient)
    {
        InitializeComponent();
        _apiClient = apiClient;

        txtSearch = new TextBox { Location = new Point(12, 12), Size = new Size(200, 23), PlaceholderText = "Search products..." };
        btnSearch = new Button { Location = new Point(218, 11), Size = new Size(80, 24), Text = "Search", UseVisualStyleBackColor = true };
        lblStatus = new Label { Location = new Point(12, 395), Size = new Size(760, 20), Text = "Ready" };

        btnSearch.Click += btnSearch_Click;
        txtSearch.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) btnSearch_Click(s!, e); };

        Controls.Add(txtSearch);
        Controls.Add(btnSearch);
        Controls.Add(lblStatus);

        ClientSize = new Size(784, 420);
    }

    private async void ProductForm_Load(object sender, EventArgs e)
    {
        await LoadProductsAsync();
    }

    private async Task LoadProductsAsync()
    {
        SetLoading(true);
        try
        {
            var products = await _apiClient.GetProductsAsync(txtSearch.Text.Trim());
            dgvProducts.DataSource = products;
            lblStatus.Text = $"Loaded {products.Count} product(s).";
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

    private async void btnSearch_Click(object sender, EventArgs e)
    {
        await LoadProductsAsync();
    }

    private async void btnReload_Click(object sender, EventArgs e)
    {
        txtSearch.Clear();
        await LoadProductsAsync();
    }

    private async void btnCreate_Click(object sender, EventArgs e)
    {
        if (!ValidateInput(out var error))
        {
            ShowError(error);
            return;
        }

        SetLoading(true);
        try
        {
            await _apiClient.CreateProductAsync(ReadProductFromInput());
            ClearInput();
            await LoadProductsAsync();
            lblStatus.Text = "Product created successfully.";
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

    private async void btnUpdate_Click(object sender, EventArgs e)
    {
        if (!int.TryParse(txtProductId.Text, out var productId))
        {
            ShowError("Select a product from the list to update.");
            return;
        }

        if (!ValidateInput(out var error))
        {
            ShowError(error);
            return;
        }

        SetLoading(true);
        try
        {
            var input = ReadProductFromInput();
            input.ProductId = productId;
            await _apiClient.UpdateProductAsync(input);
            await LoadProductsAsync();
            lblStatus.Text = "Product updated successfully.";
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

    private async void btnDelete_Click(object sender, EventArgs e)
    {
        if (!int.TryParse(txtProductId.Text, out var productId))
        {
            ShowError("Select a product from the list to delete.");
            return;
        }

        var confirm = MessageBox.Show(
            $"Delete product '{txtProductCode.Text}' (ID: {productId})?",
            "Confirm Delete",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning
        );
        if (confirm != DialogResult.Yes)
            return;

        SetLoading(true);
        try
        {
            await _apiClient.DeleteProductAsync(productId);
            ClearInput();
            await LoadProductsAsync();
            lblStatus.Text = "Product deleted successfully.";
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

    private ProductDto ReadProductFromInput()
    {
        decimal.TryParse(txtUnitPrice.Text, out var unitPrice);
        int.TryParse(txtStockQuantity.Text, out var stockQuantity);

        return new ProductDto
        {
            ProductCode = txtProductCode.Text.Trim(),
            ProductName = txtProductName.Text.Trim(),
            Unit = txtUnit.Text.Trim(),
            UnitPrice = unitPrice,
            StockQuantity = stockQuantity
        };
    }

    private bool ValidateInput(out string error)
    {
        error = "";
        if (string.IsNullOrWhiteSpace(txtProductCode.Text))
        {
            error = "Product code is required.";
            return false;
        }
        if (!decimal.TryParse(txtUnitPrice.Text, out var price) || price < 0)
        {
            error = "Unit price must be a non-negative number.";
            return false;
        }
        if (!int.TryParse(txtStockQuantity.Text, out var qty) || qty < 0)
        {
            error = "Stock quantity must be a non-negative integer.";
            return false;
        }
        return true;
    }

    private void ClearInput()
    {
        txtProductId.Clear();
        txtProductCode.Clear();
        txtProductName.Clear();
        txtUnit.Clear();
        txtUnitPrice.Clear();
        txtStockQuantity.Clear();
    }

    private void dgvProducts_SelectionChanged(object sender, EventArgs e)
    {
        if (dgvProducts.CurrentRow?.DataBoundItem is not ProductDto selected)
            return;

        txtProductId.Text = selected.ProductId.ToString();
        txtProductCode.Text = selected.ProductCode;
        txtProductName.Text = selected.ProductName ?? string.Empty;
        txtUnit.Text = selected.Unit ?? string.Empty;
        txtUnitPrice.Text = selected.UnitPrice.ToString();
        txtStockQuantity.Text = selected.StockQuantity.ToString();
    }

    private void SetLoading(bool loading)
    {
        _isLoading = loading;
        Cursor = loading ? Cursors.WaitCursor : Cursors.Default;
        btnCreate.Enabled = !loading;
        btnUpdate.Enabled = !loading;
        btnDelete.Enabled = !loading;
        btnReload.Enabled = !loading;
        btnSearch.Enabled = !loading;
        dgvProducts.Enabled = !loading;
        lblStatus.Text = loading ? "Loading..." : lblStatus.Text;
    }

    private static void ShowError(string message)
    {
        MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
