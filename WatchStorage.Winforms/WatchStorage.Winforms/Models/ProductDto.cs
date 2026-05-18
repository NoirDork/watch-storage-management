namespace WatchStorage.Winforms.Models;

public class ProductDto
{
    public int ProductId { get; set; }
    public string ProductCode { get; set; } = string.Empty;
    public string? ProductName { get; set; }
    public string? Unit { get; set; }
    public decimal UnitPrice { get; set; }
    public int StockQuantity { get; set; }
    public bool IsActive { get; set; }

    public string DisplayText => $"{ProductCode} - {ProductName}";
}
