using WatchStorage.Contracts.Common;
using WatchStorage.Contracts.Orders;

namespace WatchStorage.Services;

public interface IOrderService
{
    Task<PagedResponse<OrderResponse>> GetAllAsync(string? search, int page, int pageSize);
    Task<OrderResponse?> GetByIdAsync(int id);
    Task<OrderResponse> CreateAsync(CreateOrderRequest request);
    Task<bool> DeleteAsync(int id);
    Task<OrderResponse?> CancelAsync(int id);
}
