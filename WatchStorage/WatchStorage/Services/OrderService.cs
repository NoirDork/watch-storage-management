using Microsoft.EntityFrameworkCore;
using WatchStorage.Contracts.Common;
using WatchStorage.Contracts.Orders;
using WatchStorage.Data;
using WatchStorage.Models;

namespace WatchStorage.Services;

public class OrderService : IOrderService
{
    private readonly WatchStorageDbContext _dbContext;

    public OrderService(WatchStorageDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<PagedResponse<OrderResponse>> GetAllAsync(string? search, int page, int pageSize)
    {
        var query = _dbContext.Orders
            .AsNoTracking()
            .Include(x => x.Customer)
            .Include(x => x.Items)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(x =>
                x.OrderCode.ToLower().Contains(term) ||
                (x.Customer != null && x.Customer.FullName != null && x.Customer.FullName.ToLower().Contains(term)) ||
                (x.Customer != null && x.Customer.CustomerCode.ToLower().Contains(term)));
        }

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderByDescending(x => x.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResponse<OrderResponse>
        {
            Items = items.Select(MapToResponse).ToList(),
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public async Task<OrderResponse?> GetByIdAsync(int id)
    {
        var order = await _dbContext.Orders
            .AsNoTracking()
            .Include(x => x.Customer)
            .Include(x => x.Items)
            .ThenInclude(x => x.Product)
            .FirstOrDefaultAsync(x => x.OrderId == id);

        return order is null ? null : MapToResponse(order);
    }

    public async Task<OrderResponse> CreateAsync(CreateOrderRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.OrderCode))
        {
            throw new ArgumentException("OrderCode is required.");
        }

        if (request.Items.Count == 0 || request.Items.Any(x => x.Quantity <= 0))
        {
            throw new ArgumentException("Order must contain items with Quantity > 0.");
        }

        var customerExists = await _dbContext.Customers.AnyAsync(x => x.CustomerId == request.CustomerId);
        if (!customerExists)
        {
            throw new KeyNotFoundException("Customer not found.");
        }

        var productIds = request.Items.Select(x => x.ProductId).Distinct().ToList();
        var products = await _dbContext.Products
            .Where(x => productIds.Contains(x.ProductId) && x.IsActive)
            .ToListAsync();

        var invalidProductIds = productIds.Except(products.Select(x => x.ProductId)).ToList();
        if (invalidProductIds.Count > 0)
        {
            throw new ArgumentException("One or more products were not found or are inactive.");
        }

        foreach (var item in request.Items)
        {
            var product = products.First(x => x.ProductId == item.ProductId);
            if (product.StockQuantity < item.Quantity)
            {
                throw new InvalidOperationException(
                    $"Insufficient stock for product '{product.ProductCode}'. Available: {product.StockQuantity}, requested: {item.Quantity}.");
            }
        }

        await using var transaction = await _dbContext.Database.BeginTransactionAsync();

        try
        {
            var order = new Order
            {
                OrderCode = request.OrderCode.Trim(),
                CustomerId = request.CustomerId,
                OrderDate = request.OrderDate == default ? DateTime.UtcNow : request.OrderDate,
                Note = request.Note?.Trim(),
                OrderStatus = OrderStatus.Completed,
                CreatedAt = DateTime.UtcNow
            };

            foreach (var item in request.Items)
            {
                var product = products.First(x => x.ProductId == item.ProductId);
                product.StockQuantity -= item.Quantity;

                order.Items.Add(new OrderItem
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice
                });
            }

            _dbContext.Orders.Add(order);
            await _dbContext.SaveChangesAsync();

            await transaction.CommitAsync();

            var createdOrder = await _dbContext.Orders
                .AsNoTracking()
                .Include(x => x.Customer)
                .Include(x => x.Items)
                .ThenInclude(x => x.Product)
                .FirstOrDefaultAsync(x => x.OrderId == order.OrderId);

            return MapToResponse(createdOrder!);
        }
        catch (DbUpdateException ex) when (IsUniqueConstraintViolation(ex))
        {
            await transaction.RollbackAsync();
            throw new InvalidOperationException("OrderCode already exists.");
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var order = await _dbContext.Orders
            .Include(x => x.Items)
            .ThenInclude(x => x.Product)
            .FirstOrDefaultAsync(x => x.OrderId == id);

        if (order is null)
        {
            return false;
        }

        await using var transaction = await _dbContext.Database.BeginTransactionAsync();

        try
        {
            foreach (var item in order.Items)
            {
                if (item.Product != null)
                {
                    item.Product.StockQuantity += item.Quantity;
                }
            }

            _dbContext.Orders.Remove(order);
            await _dbContext.SaveChangesAsync();
            await transaction.CommitAsync();

            return true;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<OrderResponse?> CancelAsync(int id)
    {
        var order = await _dbContext.Orders
            .Include(x => x.Items)
            .ThenInclude(x => x.Product)
            .FirstOrDefaultAsync(x => x.OrderId == id);

        if (order is null)
        {
            return null;
        }

        if (order.OrderStatus == OrderStatus.Cancelled)
        {
            throw new InvalidOperationException("Order is already cancelled.");
        }

        await using var transaction = await _dbContext.Database.BeginTransactionAsync();

        try
        {
            order.OrderStatus = OrderStatus.Cancelled;
            order.UpdatedAt = DateTime.UtcNow;

            foreach (var item in order.Items)
            {
                if (item.Product != null)
                {
                    item.Product.StockQuantity += item.Quantity;
                }
            }

            await _dbContext.SaveChangesAsync();
            await transaction.CommitAsync();

            var updatedOrder = await _dbContext.Orders
                .AsNoTracking()
                .Include(x => x.Customer)
                .Include(x => x.Items)
                .ThenInclude(x => x.Product)
                .FirstOrDefaultAsync(x => x.OrderId == id);

            return MapToResponse(updatedOrder!);
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    private static OrderResponse MapToResponse(Order order)
    {
        return new OrderResponse
        {
            OrderId = order.OrderId,
            OrderCode = order.OrderCode,
            CustomerId = order.CustomerId,
            CustomerCode = order.Customer?.CustomerCode,
            CustomerName = order.Customer?.FullName,
            OrderDate = order.OrderDate,
            Note = order.Note,
            TotalAmount = order.TotalAmount,
            OrderStatus = order.OrderStatus.ToString(),
            CreatedAt = order.CreatedAt,
            UpdatedAt = order.UpdatedAt,
            Items = order.Items.Select(item => new OrderItemResponse
            {
                OrderItemId = item.OrderItemId,
                OrderId = item.OrderId,
                ProductId = item.ProductId,
                ProductCode = item.Product?.ProductCode,
                ProductName = item.Product?.ProductName,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice,
                LineTotal = item.LineTotal
            }).ToList()
        };
    }

    private static bool IsUniqueConstraintViolation(DbUpdateException exception)
    {
        var msg = exception.InnerException?.Message ?? string.Empty;
        return msg.Contains("UNIQUE", StringComparison.OrdinalIgnoreCase)
            || msg.Contains("duplicate", StringComparison.OrdinalIgnoreCase);
    }
}
