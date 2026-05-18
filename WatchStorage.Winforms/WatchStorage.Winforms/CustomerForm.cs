using WatchStorage.Winforms.Models;
using WatchStorage.Winforms.Services;

namespace WatchStorage.Winforms;

public partial class CustomerForm : Form
{
    private readonly ApiClient _apiClient;
    private readonly TextBox txtSearch;
    private readonly Button btnSearch;
    private readonly Label lblStatus;
    private bool _isLoading;

    public CustomerForm(ApiClient apiClient)
    {
        InitializeComponent();
        _apiClient = apiClient;

        txtSearch = new TextBox { Location = new Point(12, 12), Size = new Size(200, 23), PlaceholderText = "Search customers..." };
        btnSearch = new Button { Location = new Point(218, 11), Size = new Size(80, 24), Text = "Search", UseVisualStyleBackColor = true };
        lblStatus = new Label { Location = new Point(12, 395), Size = new Size(760, 20), Text = "Ready" };

        btnSearch.Click += btnSearch_Click;
        txtSearch.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) btnSearch_Click(s!, e); };

        Controls.Add(txtSearch);
        Controls.Add(btnSearch);
        Controls.Add(lblStatus);

        ClientSize = new Size(784, 420);
    }

    private async void CustomerForm_Load(object sender, EventArgs e)
    {
        await LoadCustomersAsync();
    }

    private async Task LoadCustomersAsync()
    {
        SetLoading(true);
        try
        {
            var customers = await _apiClient.GetCustomersAsync(txtSearch.Text.Trim());
            dgvCustomers.DataSource = customers;
            lblStatus.Text = $"Loaded {customers.Count} customer(s).";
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
        await LoadCustomersAsync();
    }

    private async void btnReload_Click(object sender, EventArgs e)
    {
        txtSearch.Clear();
        await LoadCustomersAsync();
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
            await _apiClient.CreateCustomerAsync(ReadCustomerFromInput());
            ClearInput();
            await LoadCustomersAsync();
            lblStatus.Text = "Customer created successfully.";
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
        if (!int.TryParse(txtCustomerId.Text, out var customerId))
        {
            ShowError("Select a customer from the list to update.");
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
            var input = ReadCustomerFromInput();
            input.CustomerId = customerId;
            await _apiClient.UpdateCustomerAsync(input);
            await LoadCustomersAsync();
            lblStatus.Text = "Customer updated successfully.";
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
        if (!int.TryParse(txtCustomerId.Text, out var customerId))
        {
            ShowError("Select a customer from the list to delete.");
            return;
        }

        var confirm = MessageBox.Show(
            $"Delete customer '{txtCustomerCode.Text}' (ID: {customerId})?",
            "Confirm Delete",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning
        );
        if (confirm != DialogResult.Yes)
            return;

        SetLoading(true);
        try
        {
            await _apiClient.DeleteCustomerAsync(customerId);
            ClearInput();
            await LoadCustomersAsync();
            lblStatus.Text = "Customer deleted successfully.";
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

    private CustomerDto ReadCustomerFromInput()
    {
        return new CustomerDto
        {
            CustomerCode = txtCustomerCode.Text.Trim(),
            FullName = txtFullName.Text.Trim(),
            Phone = txtPhone.Text.Trim(),
            AddressLine = txtAddressLine.Text.Trim()
        };
    }

    private bool ValidateInput(out string error)
    {
        error = "";
        if (string.IsNullOrWhiteSpace(txtCustomerCode.Text))
        {
            error = "Customer code is required.";
            return false;
        }
        return true;
    }

    private void ClearInput()
    {
        txtCustomerId.Clear();
        txtCustomerCode.Clear();
        txtFullName.Clear();
        txtPhone.Clear();
        txtAddressLine.Clear();
    }

    private void dgvCustomers_SelectionChanged(object sender, EventArgs e)
    {
        if (dgvCustomers.CurrentRow?.DataBoundItem is not CustomerDto selected)
            return;

        txtCustomerId.Text = selected.CustomerId.ToString();
        txtCustomerCode.Text = selected.CustomerCode;
        txtFullName.Text = selected.FullName ?? string.Empty;
        txtPhone.Text = selected.Phone ?? string.Empty;
        txtAddressLine.Text = selected.AddressLine ?? string.Empty;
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
        dgvCustomers.Enabled = !loading;
        lblStatus.Text = loading ? "Loading..." : lblStatus.Text;
    }

    private static void ShowError(string message)
    {
        MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
