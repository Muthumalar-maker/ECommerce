using ECommerce.Api.Interfaces;
using ECommerce.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrderItemsController : ControllerBase
{
    private readonly IOrderItemService _orderItemService;

    public OrderItemsController(IOrderItemService orderItemService)
    {
        _orderItemService = orderItemService;
    }

    // GET: api/orderitems
    [HttpGet]
    public async Task<IActionResult> GetOrderItems()
    {
        var orderItems = await _orderItemService.GetAllAsync();
        return Ok(orderItems.Select(ToResponse));
    }

    // GET: api/orderitems/1
    [HttpGet("{id}")]
    public async Task<IActionResult> GetOrderItemById(int id)
    {
        var orderItem = await _orderItemService.GetByIdAsync(id);

        if (orderItem is null)
        {
            return NotFound(new { message = "Order item not found." });
        }

        return Ok(ToResponse(orderItem));
    }

    // POST: api/orderitems
    [HttpPost]
    public async Task<IActionResult> CreateOrderItem([FromBody] OrderItem orderItem)
    {
        try
        {
            var createdItem = await _orderItemService.CreateAsync(orderItem);
            return CreatedAtAction(
                nameof(GetOrderItemById),
                new { id = createdItem.OrderItemId },
                ToResponse(createdItem));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    // PUT: api/orderitems/1
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateOrderItem(
        int id,
        [FromBody] OrderItem orderItem)
    {
        try
        {
            var updated = await _orderItemService.UpdateAsync(id, orderItem);

            if (!updated)
            {
                return NotFound(new { message = "Order item not found." });
            }

            return Ok(new { message = "Order item updated successfully." });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    // DELETE: api/orderitems/1
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteOrderItem(int id)
    {
        try
        {
            var deleted = await _orderItemService.DeleteAsync(id);

            if (!deleted)
            {
                return NotFound(new { message = "Order item not found." });
            }

            return Ok(new
            {
                message = "Order item deleted successfully. Product stock restored."
            });
        }
        catch (KeyNotFoundException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    private static object ToResponse(OrderItem orderItem)
    {
        return new
        {
            orderItem.OrderItemId,
            orderItem.OrderId,
            orderItem.ProductId,
            ProductName = orderItem.Product?.ProductName,
            orderItem.Quantity,
            orderItem.UnitPrice,
            orderItem.Subtotal
        };
    }
}
