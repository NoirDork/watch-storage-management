namespace WatchStorage.Contracts.Dashboard;

public class DashboardResponse
{
    public decimal TotalRevenue { get; set; }
    public int TotalOrders { get; set; }
    public int PendingOrders { get; set; }
    public int CompletedOrders { get; set; }
    public int CancelledOrders { get; set; }
    public int TotalProducts { get; set; }
    public int TotalCustomers { get; set; }
    public List<BestSellingProduct> BestSellingProducts { get; set; } = [];
    public List<LowStockProduct> LowStockProducts { get; set; } = [];
    public List<OrderByDate> OrdersByDate { get; set; } = [];
    public DateTime CalculatedFrom { get; set; }
    public DateTime CalculatedTo { get; set; }
}

public class BestSellingProduct
{
    public int ProductId { get; set; }
    public string ProductCode { get; set; } = string.Empty;
    public string? ProductName { get; set; }
    public int TotalQuantitySold { get; set; }
    public decimal TotalRevenue { get; set; }
}

public class LowStockProduct
{
    public int ProductId { get; set; }
    public string ProductCode { get; set; } = string.Empty;
    public string? ProductName { get; set; }
    public int StockQuantity { get; set; }
}

public class OrderByDate
{
    public DateTime Date { get; set; }
    public int OrderCount { get; set; }
    public decimal Revenue { get; set; }
}
