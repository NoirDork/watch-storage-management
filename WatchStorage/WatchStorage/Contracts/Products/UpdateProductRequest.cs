using System.ComponentModel.DataAnnotations;

namespace WatchStorage.Contracts.Products;

public class UpdateProductRequest
{
    [Required]
    public string ProductCode { get; set; } = string.Empty;

    public string? ProductName { get; set; }

    public string? Unit { get; set; }

    [Range(0, double.MaxValue)]
    public decimal UnitPrice { get; set; }

    [Range(0, int.MaxValue)]
    public int StockQuantity { get; set; }
}
