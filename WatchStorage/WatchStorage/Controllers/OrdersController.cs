using Microsoft.AspNetCore.Mvc;
using WatchStorage.Contracts.Common;
using WatchStorage.Contracts.Orders;
using WatchStorage.Services;

namespace WatchStorage.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? search,
        [FromQuery] int? page,
        [FromQuery] int? pageSize)
    {
        var p = page ?? 1;
        var ps = pageSize ?? 10000;

        var result = await _orderService.GetAllAsync(search, p, ps);

        if (page.HasValue || pageSize.HasValue)
        {
            return Ok(result);
        }

        return Ok(result.Items);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderResponse>> GetById(int id)
    {
        var order = await _orderService.GetByIdAsync(id);
        if (order is null)
        {
            return NotFound(new { message = "Order not found." });
        }
        return Ok(order);
    }

    [HttpPost]
    public async Task<ActionResult<OrderResponse>> Create([FromBody] CreateOrderRequest request)
    {
        try
        {
            var order = await _orderService.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = order.OrderId }, order);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _orderService.DeleteAsync(id);
        if (!deleted)
        {
            return NotFound(new { message = "Order not found." });
        }
        return NoContent();
    }

    [HttpPut("{id:int}/cancel")]
    public async Task<ActionResult<OrderResponse>> Cancel(int id)
    {
        try
        {
            var order = await _orderService.CancelAsync(id);
            if (order is null)
            {
                return NotFound(new { message = "Order not found." });
            }
            return Ok(order);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }
}
