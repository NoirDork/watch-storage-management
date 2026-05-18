using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using WatchStorage.Winforms.Models;

namespace WatchStorage.Winforms.Services;

public class ApiClient
{
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _jsonOptions = new(JsonSerializerDefaults.Web);

    public ApiClient(string baseUrl)
    {
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/"),
            Timeout = TimeSpan.FromSeconds(30)
        };
    }

    public async Task<List<ProductDto>> GetProductsAsync(string? search = null)
    {
        var url = "api/products";
        if (!string.IsNullOrWhiteSpace(search))
        {
            url += $"?search={Uri.EscapeDataString(search)}";
        }
        return await ReadListAsync<ProductDto>(url);
    }

    public async Task<List<CustomerDto>> GetCustomersAsync(string? search = null)
    {
        var url = "api/customers";
        if (!string.IsNullOrWhiteSpace(search))
        {
            url += $"?search={Uri.EscapeDataString(search)}";
        }
        return await ReadListAsync<CustomerDto>(url);
    }

    public async Task<List<OrderDto>> GetOrdersAsync(string? search = null)
    {
        var url = "api/orders";
        if (!string.IsNullOrWhiteSpace(search))
        {
            url += $"?search={Uri.EscapeDataString(search)}";
        }
        return await ReadListAsync<OrderDto>(url);
    }

    public async Task<ProductDto> CreateProductAsync(ProductDto product)
    {
        var response = await _httpClient.PostAsJsonAsync("api/products", new
        {
            product.ProductCode,
            product.ProductName,
            product.Unit,
            product.UnitPrice,
            product.StockQuantity
        });

        return await ReadResponseAsync<ProductDto>(response);
    }

    public async Task<ProductDto> UpdateProductAsync(ProductDto product)
    {
        var response = await _httpClient.PutAsJsonAsync($"api/products/{product.ProductId}", new
        {
            product.ProductCode,
            product.ProductName,
            product.Unit,
            product.UnitPrice,
            product.StockQuantity
        });

        return await ReadResponseAsync<ProductDto>(response);
    }

    public async Task DeleteProductAsync(int productId)
    {
        var response = await _httpClient.DeleteAsync($"api/products/{productId}");
        await EnsureSuccessAsync(response);
    }

    public async Task<CustomerDto> CreateCustomerAsync(CustomerDto customer)
    {
        var response = await _httpClient.PostAsJsonAsync("api/customers", new
        {
            customer.CustomerCode,
            customer.FullName,
            customer.Phone,
            customer.AddressLine
        });

        return await ReadResponseAsync<CustomerDto>(response);
    }

    public async Task<CustomerDto> UpdateCustomerAsync(CustomerDto customer)
    {
        var response = await _httpClient.PutAsJsonAsync($"api/customers/{customer.CustomerId}", new
        {
            customer.CustomerCode,
            customer.FullName,
            customer.Phone,
            customer.AddressLine
        });

        return await ReadResponseAsync<CustomerDto>(response);
    }

    public async Task DeleteCustomerAsync(int customerId)
    {
        var response = await _httpClient.DeleteAsync($"api/customers/{customerId}");
        await EnsureSuccessAsync(response);
    }

    public async Task<OrderDto> CreateOrderAsync(string orderCode, int customerId, DateTime orderDate, string? note, List<OrderItemCreateModel> items)
    {
        var payload = new
        {
            OrderCode = orderCode,
            CustomerId = customerId,
            OrderDate = orderDate,
            Note = note,
            Items = items.Select(x => new
            {
                x.ProductId,
                x.Quantity,
                x.UnitPrice
            }).ToList()
        };

        var response = await _httpClient.PostAsJsonAsync("api/orders", payload);
        return await ReadResponseAsync<OrderDto>(response);
    }

    public async Task<OrderDto> CancelOrderAsync(int orderId)
    {
        var response = await _httpClient.PutAsJsonAsync($"api/orders/{orderId}/cancel", new { });
        return await ReadResponseAsync<OrderDto>(response);
    }

    public async Task DeleteOrderAsync(int orderId)
    {
        var response = await _httpClient.DeleteAsync($"api/orders/{orderId}");
        await EnsureSuccessAsync(response);
    }

    public async Task<DashboardDto> GetDashboardAsync(DateTime? fromDate = null, DateTime? toDate = null)
    {
        var queryParams = new List<string>();
        if (fromDate.HasValue)
            queryParams.Add($"fromDate={fromDate.Value:yyyy-MM-dd}");
        if (toDate.HasValue)
            queryParams.Add($"toDate={toDate.Value:yyyy-MM-dd}");

        var query = queryParams.Count > 0 ? "?" + string.Join("&", queryParams) : "";
        var response = await _httpClient.GetAsync($"api/dashboard{query}");
        return await ReadResponseAsync<DashboardDto>(response);
    }

    private async Task<List<T>> ReadListAsync<T>(string url)
    {
        var response = await _httpClient.GetAsync(url);
        return await ReadResponseAsync<List<T>>(response);
    }

    private async Task<T> ReadResponseAsync<T>(HttpResponseMessage response)
    {
        if (!response.IsSuccessStatusCode)
        {
            await ThrowFriendlyException(response);
        }

        var payload = await response.Content.ReadFromJsonAsync<T>(_jsonOptions);
        if (payload is null)
        {
            throw new InvalidOperationException("API returned empty response.");
        }

        return payload;
    }

    private async Task EnsureSuccessAsync(HttpResponseMessage response)
    {
        if (!response.IsSuccessStatusCode)
        {
            await ThrowFriendlyException(response);
        }
    }

    private static async Task ThrowFriendlyException(HttpResponseMessage response)
    {
        var text = await response.Content.ReadAsStringAsync();
        var apiMessage = ExtractApiMessage(text);
        var message = $"Request failed with status {(int)response.StatusCode}.";

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            message = apiMessage ?? "Data not found.";
        }
        else if (response.StatusCode == HttpStatusCode.Conflict)
        {
            message = apiMessage ?? "Data conflict detected.";
        }
        else if (response.StatusCode == HttpStatusCode.BadRequest)
        {
            message = apiMessage ?? "Input data is invalid.";
        }
        else if (!string.IsNullOrWhiteSpace(apiMessage))
        {
            message = apiMessage;
        }
        else if (!string.IsNullOrWhiteSpace(text))
        {
            message = $"{message} Details: {text}";
        }

        throw new InvalidOperationException(message);
    }

    private static string? ExtractApiMessage(string? responseBody)
    {
        if (string.IsNullOrWhiteSpace(responseBody))
            return null;

        try
        {
            using var doc = JsonDocument.Parse(responseBody);
            var root = doc.RootElement;

            if (root.ValueKind == JsonValueKind.Object
                && root.TryGetProperty("message", out var messageProp)
                && messageProp.ValueKind == JsonValueKind.String)
            {
                return messageProp.GetString();
            }
        }
        catch (JsonException)
        {
        }

        return null;
    }
}

public class OrderItemCreateModel
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

public class DashboardDto
{
    public decimal TotalRevenue { get; set; }
    public int TotalOrders { get; set; }
    public int PendingOrders { get; set; }
    public int CompletedOrders { get; set; }
    public int CancelledOrders { get; set; }
    public int TotalProducts { get; set; }
    public int TotalCustomers { get; set; }
    public List<BestSellingProductDto> BestSellingProducts { get; set; } = [];
    public List<LowStockProductDto> LowStockProducts { get; set; } = [];
}

public class BestSellingProductDto
{
    public int ProductId { get; set; }
    public string ProductCode { get; set; } = string.Empty;
    public string? ProductName { get; set; }
    public int TotalQuantitySold { get; set; }
    public decimal TotalRevenue { get; set; }
}

public class LowStockProductDto
{
    public int ProductId { get; set; }
    public string ProductCode { get; set; } = string.Empty;
    public string? ProductName { get; set; }
    public int StockQuantity { get; set; }
}
