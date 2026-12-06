using ECommerce.Api.Data;
using ECommerce.Api.Interfaces;
using ECommerce.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly ApplicationDbContext _context;

    public OrderRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task<List<Order>> GetAllAsync()
    {
        return _context.Orders
            .AsNoTracking()
            .Include(order => order.Customer)
            .ToListAsync();
    }

    public Task<Order?> GetByIdAsync(int id)
    {
        return _context.Orders
            .Include(order => order.Customer)
            .FirstOrDefaultAsync(order => order.OrderId == id);
    }

    public async Task<Order> CreateAsync(Order order)
    {
        _context.Orders.Add(order);
        await _context.SaveChangesAsync();
        return order;
    }

    public async Task<bool> UpdateAsync(Order order)
    {
        _context.Orders.Update(order);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var order = await _context.Orders
            .FirstOrDefaultAsync(item => item.OrderId == id);

        if (order is null)
        {
            return false;
        }

        _context.Orders.Remove(order);
        await _context.SaveChangesAsync();
        return true;
    }

    public Task<bool> ExistsAsync(int id)
    {
        return _context.Orders.AnyAsync(order => order.OrderId == id);
    }

    public Task<bool> CustomerExistsAsync(int customerId)
    {
        return _context.Customers.AnyAsync(customer => customer.CustomerId == customerId);
    }

    public Task<bool> HasOrderItemsAsync(int orderId)
    {
        return _context.OrderItems.AnyAsync(item => item.OrderId == orderId);
    }
}
