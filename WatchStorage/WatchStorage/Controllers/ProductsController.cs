using Microsoft.AspNetCore.Mvc;
using WatchStorage.Contracts.Common;
using WatchStorage.Contracts.Products;
using WatchStorage.Services;

namespace WatchStorage.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? search,
        [FromQuery] int? page,
        [FromQuery] int? pageSize)
    {
        var p = page ?? 1;
        var ps = pageSize ?? 10000;

        var result = await _productService.GetAllAsync(search, p, ps);

        if (page.HasValue || pageSize.HasValue)
        {
            return Ok(result);
        }

        return Ok(result.Items);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductResponse>> GetById(int id)
    {
        var product = await _productService.GetByIdAsync(id);
        if (product is null)
        {
            return NotFound(new { message = "Product not found." });
        }
        return Ok(product);
    }

    [HttpPost]
    public async Task<ActionResult<ProductResponse>> Create([FromBody] CreateProductRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.ProductCode))
        {
            return BadRequest(new { message = "ProductCode is required." });
        }

        if (request.UnitPrice < 0)
        {
            return BadRequest(new { message = "UnitPrice must be greater than or equal 0." });
        }

        if (request.StockQuantity < 0)
        {
            return BadRequest(new { message = "StockQuantity must be greater than or equal 0." });
        }

        try
        {
            var product = await _productService.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = product.ProductId }, product);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ProductResponse>> Update(int id, [FromBody] UpdateProductRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.ProductCode))
        {
            return BadRequest(new { message = "ProductCode is required." });
        }

        try
        {
            var product = await _productService.UpdateAsync(id, request);
            return Ok(product);
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { message = "Product not found." });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _productService.DeleteAsync(id);
        if (!deleted)
        {
            return NotFound(new { message = "Product not found." });
        }
        return NoContent();
    }
}
