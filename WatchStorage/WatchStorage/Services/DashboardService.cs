using Microsoft.EntityFrameworkCore;
using WatchStorage.Contracts.Dashboard;
using WatchStorage.Data;
using WatchStorage.Models;

namespace WatchStorage.Services;

public class DashboardService : IDashboardService
{
    private readonly WatchStorageDbContext _dbContext;

    public DashboardService(WatchStorageDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<DashboardResponse> GetDashboardAsync(DateTime? fromDate, DateTime? toDate)
    {
        var from = fromDate ?? DateTime.UtcNow.AddMonths(-1);
        var to = toDate ?? DateTime.UtcNow;

        var ordersQuery = _dbContext.Orders
            .AsNoTracking()
            .Include(x => x.Items)
            .Where(x => x.CreatedAt >= from && x.CreatedAt <= to);

        var allOrders = await ordersQuery.ToListAsync();

        var totalRevenue = allOrders
            .Where(x => x.OrderStatus == OrderStatus.Completed)
            .Sum(x => x.TotalAmount);

        var totalOrders = allOrders.Count;
        var pendingOrders = allOrders.Count(x => x.OrderStatus == OrderStatus.Pending);
        var completedOrders = allOrders.Count(x => x.OrderStatus == OrderStatus.Completed);
        var cancelledOrders = allOrders.Count(x => x.OrderStatus == OrderStatus.Cancelled);

        var bestSellingProducts = allOrders
            .Where(x => x.OrderStatus == OrderStatus.Completed)
            .SelectMany(x => x.Items)
            .GroupBy(x => x.ProductId)
            .Select(g => new BestSellingProduct
            {
                ProductId = g.Key,
                ProductCode = "",
                ProductName = "",
                TotalQuantitySold = g.Sum(x => x.Quantity),
                TotalRevenue = g.Sum(x => x.LineTotal)
            })
            .OrderByDescending(x => x.TotalQuantitySold)
            .Take(10)
            .ToList();

        if (bestSellingProducts.Count > 0)
        {
            var productIds = bestSellingProducts.Select(x => x.ProductId).ToList();
            var products = await _dbContext.Products
                .AsNoTracking()
                .Where(x => productIds.Contains(x.ProductId))
                .ToDictionaryAsync(x => x.ProductId);

            foreach (var item in bestSellingProducts)
            {
                if (products.TryGetValue(item.ProductId, out var product))
                {
                    item.ProductCode = product.ProductCode;
                    item.ProductName = product.ProductName;
                }
            }
        }

        var lowStockProducts = await _dbContext.Products
            .AsNoTracking()
            .Where(x => x.IsActive && x.StockQuantity <= 10)
            .OrderBy(x => x.StockQuantity)
            .Select(x => new LowStockProduct
            {
                ProductId = x.ProductId,
                ProductCode = x.ProductCode,
                ProductName = x.ProductName,
                StockQuantity = x.StockQuantity
            })
            .ToListAsync();

        var totalProducts = await _dbContext.Products.CountAsync(x => x.IsActive);
        var totalCustomers = await _dbContext.Customers.CountAsync();

        var ordersByDate = allOrders
            .Where(x => x.OrderStatus == OrderStatus.Completed)
            .GroupBy(x => x.OrderDate.Date)
            .Select(g => new OrderByDate
            {
                Date = g.Key,
                OrderCount = g.Count(),
                Revenue = g.Sum(x => x.TotalAmount)
            })
            .OrderBy(x => x.Date)
            .ToList();

        return new DashboardResponse
        {
            TotalRevenue = totalRevenue,
            TotalOrders = totalOrders,
            PendingOrders = pendingOrders,
            CompletedOrders = completedOrders,
            CancelledOrders = cancelledOrders,
            TotalProducts = totalProducts,
            TotalCustomers = totalCustomers,
            BestSellingProducts = bestSellingProducts,
            LowStockProducts = lowStockProducts,
            OrdersByDate = ordersByDate,
            CalculatedFrom = from,
            CalculatedTo = to
        };
    }
}
