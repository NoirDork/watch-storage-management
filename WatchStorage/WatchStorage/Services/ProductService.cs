using Microsoft.EntityFrameworkCore;
using WatchStorage.Contracts.Common;
using WatchStorage.Contracts.Products;
using WatchStorage.Data;
using WatchStorage.Models;

namespace WatchStorage.Services;

public class ProductService : IProductService
{
    private readonly WatchStorageDbContext _dbContext;

    public ProductService(WatchStorageDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<PagedResponse<ProductResponse>> GetAllAsync(string? search, int page, int pageSize)
    {
        var query = _dbContext.Products
            .AsNoTracking()
            .Where(x => x.IsActive);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(x =>
                x.ProductCode.ToLower().Contains(term) ||
                (x.ProductName != null && x.ProductName.ToLower().Contains(term)));
        }

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderByDescending(x => x.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => MapToResponse(x))
            .ToListAsync();

        return new PagedResponse<ProductResponse>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public async Task<ProductResponse?> GetByIdAsync(int id)
    {
        var product = await _dbContext.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ProductId == id && x.IsActive);

        return product is null ? null : MapToResponse(product);
    }

    public async Task<ProductResponse> CreateAsync(CreateProductRequest request)
    {
        var product = new Product
        {
            ProductCode = request.ProductCode.Trim(),
            ProductName = request.ProductName?.Trim(),
            Unit = request.Unit?.Trim(),
            UnitPrice = request.UnitPrice,
            StockQuantity = request.StockQuantity,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _dbContext.Products.Add(product);

        try
        {
            await _dbContext.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (IsUniqueConstraintViolation(ex))
        {
            throw new InvalidOperationException("ProductCode already exists.");
        }

        return MapToResponse(product);
    }

    public async Task<ProductResponse> UpdateAsync(int id, UpdateProductRequest request)
    {
        var product = await _dbContext.Products.FirstOrDefaultAsync(x => x.ProductId == id && x.IsActive);

        if (product is null)
        {
            throw new KeyNotFoundException("Product not found.");
        }

        product.ProductCode = request.ProductCode.Trim();
        product.ProductName = request.ProductName?.Trim();
        product.Unit = request.Unit?.Trim();
        product.UnitPrice = request.UnitPrice;
        product.StockQuantity = request.StockQuantity;
        product.UpdatedAt = DateTime.UtcNow;

        try
        {
            await _dbContext.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (IsUniqueConstraintViolation(ex))
        {
            throw new InvalidOperationException("ProductCode already exists.");
        }

        return MapToResponse(product);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var product = await _dbContext.Products.FirstOrDefaultAsync(x => x.ProductId == id);

        if (product is null)
        {
            return false;
        }

        product.IsActive = false;
        product.UpdatedAt = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync();

        return true;
    }

    private static ProductResponse MapToResponse(Product product)
    {
        return new ProductResponse
        {
            ProductId = product.ProductId,
            ProductCode = product.ProductCode,
            ProductName = product.ProductName,
            Unit = product.Unit,
            UnitPrice = product.UnitPrice,
            StockQuantity = product.StockQuantity,
            IsActive = product.IsActive,
            CreatedAt = product.CreatedAt,
            UpdatedAt = product.UpdatedAt
        };
    }

    private static bool IsUniqueConstraintViolation(DbUpdateException exception)
    {
        var msg = exception.InnerException?.Message ?? string.Empty;
        return msg.Contains("UNIQUE", StringComparison.OrdinalIgnoreCase)
            || msg.Contains("duplicate", StringComparison.OrdinalIgnoreCase);
    }
}
