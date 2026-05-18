using Microsoft.EntityFrameworkCore;
using WatchStorage.Contracts.Common;
using WatchStorage.Contracts.Customers;
using WatchStorage.Data;
using WatchStorage.Models;

namespace WatchStorage.Services;

public class CustomerService : ICustomerService
{
    private readonly WatchStorageDbContext _dbContext;

    public CustomerService(WatchStorageDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<PagedResponse<CustomerResponse>> GetAllAsync(string? search, int page, int pageSize)
    {
        var query = _dbContext.Customers.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(x =>
                x.CustomerCode.ToLower().Contains(term) ||
                (x.FullName != null && x.FullName.ToLower().Contains(term)) ||
                (x.Phone != null && x.Phone.Contains(term)));
        }

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderByDescending(x => x.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => MapToResponse(x))
            .ToListAsync();

        return new PagedResponse<CustomerResponse>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public async Task<CustomerResponse?> GetByIdAsync(int id)
    {
        var customer = await _dbContext.Customers
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.CustomerId == id);

        return customer is null ? null : MapToResponse(customer);
    }

    public async Task<CustomerResponse> CreateAsync(CreateCustomerRequest request)
    {
        var customer = new Customer
        {
            CustomerCode = request.CustomerCode.Trim(),
            FullName = request.FullName?.Trim(),
            Phone = request.Phone?.Trim(),
            AddressLine = request.AddressLine?.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        _dbContext.Customers.Add(customer);

        try
        {
            await _dbContext.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (IsUniqueConstraintViolation(ex))
        {
            throw new InvalidOperationException("CustomerCode already exists.");
        }

        return MapToResponse(customer);
    }

    public async Task<CustomerResponse> UpdateAsync(int id, UpdateCustomerRequest request)
    {
        var customer = await _dbContext.Customers.FirstOrDefaultAsync(x => x.CustomerId == id);

        if (customer is null)
        {
            throw new KeyNotFoundException("Customer not found.");
        }

        customer.CustomerCode = request.CustomerCode.Trim();
        customer.FullName = request.FullName?.Trim();
        customer.Phone = request.Phone?.Trim();
        customer.AddressLine = request.AddressLine?.Trim();
        customer.UpdatedAt = DateTime.UtcNow;

        try
        {
            await _dbContext.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (IsUniqueConstraintViolation(ex))
        {
            throw new InvalidOperationException("CustomerCode already exists.");
        }

        return MapToResponse(customer);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var customer = await _dbContext.Customers.FirstOrDefaultAsync(x => x.CustomerId == id);

        if (customer is null)
        {
            return false;
        }

        var hasOrders = await _dbContext.Orders.AnyAsync(x => x.CustomerId == id);
        if (hasOrders)
        {
            throw new InvalidOperationException("Cannot delete customer because it has associated orders.");
        }

        _dbContext.Customers.Remove(customer);
        await _dbContext.SaveChangesAsync();

        return true;
    }

    private static CustomerResponse MapToResponse(Customer customer)
    {
        return new CustomerResponse
        {
            CustomerId = customer.CustomerId,
            CustomerCode = customer.CustomerCode,
            FullName = customer.FullName,
            Phone = customer.Phone,
            AddressLine = customer.AddressLine,
            CreatedAt = customer.CreatedAt,
            UpdatedAt = customer.UpdatedAt
        };
    }

    private static bool IsUniqueConstraintViolation(DbUpdateException exception)
    {
        var msg = exception.InnerException?.Message ?? string.Empty;
        return msg.Contains("UNIQUE", StringComparison.OrdinalIgnoreCase)
            || msg.Contains("duplicate", StringComparison.OrdinalIgnoreCase);
    }
}
