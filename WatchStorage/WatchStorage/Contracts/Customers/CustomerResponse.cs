namespace WatchStorage.Contracts.Customers;

public class CustomerResponse
{
    public int CustomerId { get; set; }
    public string CustomerCode { get; set; } = string.Empty;
    public string? FullName { get; set; }
    public string? Phone { get; set; }
    public string? AddressLine { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
