using WatchStorage.Contracts.Common;
using WatchStorage.Contracts.Products;

namespace WatchStorage.Services;

public interface IProductService
{
    Task<PagedResponse<ProductResponse>> GetAllAsync(string? search, int page, int pageSize);
    Task<ProductResponse?> GetByIdAsync(int id);
    Task<ProductResponse> CreateAsync(CreateProductRequest request);
    Task<ProductResponse> UpdateAsync(int id, UpdateProductRequest request);
    Task<bool> DeleteAsync(int id);
}
