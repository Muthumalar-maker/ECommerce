
using ECommerce.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public AdminController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboard()
    {
        var totalCategories = await _context.Categories.CountAsync();

        var totalProducts = await _context.Products.CountAsync();

        var totalCustomers = await _context.Customers.CountAsync();

        var totalOrders = await _context.Orders.CountAsync();

        var totalSales = await _context.Orders
            .Where(o => o.PaymentStatus == "Paid")
            .SumAsync(o => (decimal?)o.TotalAmount) ?? 0;

        var lowStockCount = await _context.Inventories
            .CountAsync(i =>
                i.AvailableStock > 0 &&
                i.AvailableStock <= i.ReorderLevel);

        var outOfStockCount = await _context.Inventories
            .CountAsync(i => i.AvailableStock == 0);

        return Ok(new
        {
            totalCategories,
            totalProducts,
            totalCustomers,
            totalOrders,
            totalSales,
            lowStockCount,
            outOfStockCount
        });
    }
}
