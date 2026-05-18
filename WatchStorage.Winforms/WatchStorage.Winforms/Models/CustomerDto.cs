namespace WatchStorage.Winforms.Models;

public class CustomerDto
{
    public int CustomerId { get; set; }
    public string CustomerCode { get; set; } = string.Empty;
    public string? FullName { get; set; }
    public string? Phone { get; set; }
    public string? AddressLine { get; set; }

    public string DisplayText => $"{CustomerCode} - {FullName}";
}
