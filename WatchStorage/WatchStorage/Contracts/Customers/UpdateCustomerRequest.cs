using System.ComponentModel.DataAnnotations;

namespace WatchStorage.Contracts.Customers;

public class UpdateCustomerRequest
{
    [Required]
    public string CustomerCode { get; set; } = string.Empty;

    public string? FullName { get; set; }

    public string? Phone { get; set; }

    public string? AddressLine { get; set; }
}
