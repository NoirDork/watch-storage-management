using WatchStorage.Contracts.Common;
using WatchStorage.Contracts.Customers;

namespace WatchStorage.Services;

public interface ICustomerService
{
    Task<PagedResponse<CustomerResponse>> GetAllAsync(string? search, int page, int pageSize);
    Task<CustomerResponse?> GetByIdAsync(int id);
    Task<CustomerResponse> CreateAsync(CreateCustomerRequest request);
    Task<CustomerResponse> UpdateAsync(int id, UpdateCustomerRequest request);
    Task<bool> DeleteAsync(int id);
}
