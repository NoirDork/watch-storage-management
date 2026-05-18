using Microsoft.AspNetCore.Mvc;
using WatchStorage.Contracts.Common;
using WatchStorage.Contracts.Customers;
using WatchStorage.Services;

namespace WatchStorage.Controllers;

[ApiController]
[Route("api/customers")]
public class CustomersController : ControllerBase
{
    private readonly ICustomerService _customerService;

    public CustomersController(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? search,
        [FromQuery] int? page,
        [FromQuery] int? pageSize)
    {
        var p = page ?? 1;
        var ps = pageSize ?? 10000;

        var result = await _customerService.GetAllAsync(search, p, ps);

        if (page.HasValue || pageSize.HasValue)
        {
            return Ok(result);
        }

        return Ok(result.Items);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CustomerResponse>> GetById(int id)
    {
        var customer = await _customerService.GetByIdAsync(id);
        if (customer is null)
        {
            return NotFound(new { message = "Customer not found." });
        }
        return Ok(customer);
    }

    [HttpPost]
    public async Task<ActionResult<CustomerResponse>> Create([FromBody] CreateCustomerRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.CustomerCode))
        {
            return BadRequest(new { message = "CustomerCode is required." });
        }

        try
        {
            var customer = await _customerService.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = customer.CustomerId }, customer);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<CustomerResponse>> Update(int id, [FromBody] UpdateCustomerRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.CustomerCode))
        {
            return BadRequest(new { message = "CustomerCode is required." });
        }

        try
        {
            var customer = await _customerService.UpdateAsync(id, request);
            return Ok(customer);
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { message = "Customer not found." });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var deleted = await _customerService.DeleteAsync(id);
            if (!deleted)
            {
                return NotFound(new { message = "Customer not found." });
            }
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }
}
