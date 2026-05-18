using System.ComponentModel.DataAnnotations;

namespace WatchStorage.Contracts.Orders;

public class CreateOrderRequest
{
    [Required]
    public string OrderCode { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int CustomerId { get; set; }

    public DateTime OrderDate { get; set; }

    public string? Note { get; set; }

    [MinLength(1)]
    public List<CreateOrderItemRequest> Items { get; set; } = new();
}
