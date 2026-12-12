using ECommerce.Api.Interfaces;
using ECommerce.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    // GET: api/orders
    [HttpGet]
    public async Task<IActionResult> GetOrders()
    {
        var orders = await _orderService.GetAllAsync();
        return Ok(orders.Select(ToResponse));
    }

    // GET: api/orders/1
    [HttpGet("{id}")]
    public async Task<IActionResult> GetOrderById(int id)
    {
        var order = await _orderService.GetByIdAsync(id);

        if (order is null)
        {
            return NotFound(new { message = "Order not found." });
        }

        return Ok(ToResponse(order));
    }

    // POST: api/orders
    [HttpPost]
    public async Task<IActionResult> CreateOrder([FromBody] Order order)
    {
        try
        {
            var createdOrder = await _orderService.CreateAsync(order);
            return CreatedAtAction(
                nameof(GetOrderById),
                new { id = createdOrder.OrderId },
                ToResponse(createdOrder));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // PUT: api/orders/1
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateOrder(
        int id,
        [FromBody] Order order)
    {
        try
        {
            var updated = await _orderService.UpdateAsync(id, order);

            if (!updated)
            {
                return NotFound(new { message = "Order not found." });
            }

            return Ok(new { message = "Order updated successfully." });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }


    [HttpPost("{id:int}/cancel")]
    [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
    public async Task<IActionResult> CancelOrder(int id)
    {
        try
        {
            var cancelled = await _orderService.CancelAsync(id);

            if (!cancelled)
            {
                return NotFound(new
                {
                    message = "Order not found."
                });
            }

            return Ok(new
            {
                message = "Order cancelled successfully. Inventory stock restored."
            });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new
            {
                message = ex.Message
            });
        }
    }


    // DELETE: api/orders/1
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteOrder(int id)
    {
        try
        {
            var deleted = await _orderService.DeleteAsync(id);

            if (!deleted)
            {
                return NotFound(new { message = "Order not found." });
            }

            return Ok(new { message = "Order deleted successfully." });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    private static object ToResponse(Order order)
    {
        return new
        {
            order.OrderId,
            order.CustomerId,
            CustomerName = order.Customer?.FullName,
            order.OrderDate,
            order.TotalAmount,
            order.OrderStatus,
            order.PaymentStatus
        };
    }
}
