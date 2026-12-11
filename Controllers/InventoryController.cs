using ECommerce.Api.DTOs.Inventory;
using ECommerce.Api.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class InventoryController : ControllerBase
{
    private readonly IInventoryService _inventoryService;

    public InventoryController(IInventoryService inventoryService)
    {
        _inventoryService = inventoryService;
    }

    // GET: api/Inventory
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var inventory = await _inventoryService.GetAllAsync();
        return Ok(inventory);
    }

    // GET: api/Inventory/product/1
    [HttpGet("product/{productId:int}")]
    public async Task<IActionResult> GetByProductId(int productId)
    {
        var inventory =
            await _inventoryService.GetByProductIdAsync(productId);

        if (inventory == null)
            return NotFound(new { message = "Inventory not found." });

        return Ok(inventory);
    }

    // GET: api/Inventory/low-stock
    [HttpGet("low-stock")]
    public async Task<IActionResult> GetLowStock()
    {
        var inventory = await _inventoryService.GetLowStockAsync();
        return Ok(inventory);
    }

    // GET: api/Inventory/out-of-stock
    [HttpGet("out-of-stock")]
    public async Task<IActionResult> GetOutOfStock()
    {
        var inventory = await _inventoryService.GetOutOfStockAsync();
        return Ok(inventory);
    }

    // PUT: api/Inventory/1
    [HttpPut("{productId:int}")]
    public async Task<IActionResult> UpdateStock(
        int productId,
        [FromBody] UpdateInventoryDto request)
    {
        try
        {
            var updated = await _inventoryService.UpdateStockAsync(
                productId, request);

            if (!updated)
                return NotFound(new { message = "Inventory not found." });

            return Ok(new
            {
                message = "Inventory updated successfully."
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}