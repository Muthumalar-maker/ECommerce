
using System.Data;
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
        return _context.Customers.AnyAsync(
            customer => customer.CustomerId == customerId);
    }

    public Task<bool> HasOrderItemsAsync(int orderId)
    {
        return _context.OrderItems.AnyAsync(
            item => item.OrderId == orderId);
    }

    public async Task<bool> CancelAsync(int id)
    {
        await using var transaction = await _context.Database
            .BeginTransactionAsync(IsolationLevel.Serializable);

        var order = await _context.Orders
            .Include(item => item.OrderItems)
            .Include(item => item.Payment)
            .FirstOrDefaultAsync(item => item.OrderId == id);

        if (order is null)
        {
            return false;
        }

        if (order.OrderStatus != "Placed")
        {
            throw new InvalidOperationException(
                "Only placed orders can be cancelled.");
        }

        if (order.OrderItems.Count == 0)
        {
            throw new InvalidOperationException(
                "Cannot cancel an order without order items.");
        }

        foreach (var orderItem in order.OrderItems)
        {
            var product = await _context.Products
                .FirstOrDefaultAsync(
                    item => item.ProductId == orderItem.ProductId);

            if (product is null)
            {
                throw new KeyNotFoundException(
                    $"Product {orderItem.ProductId} was not found.");
            }

            var inventory = await _context.Inventories
                .FirstOrDefaultAsync(
                    item => item.ProductId == orderItem.ProductId);

            if (inventory is null)
            {
                throw new InvalidOperationException(
                    $"Inventory record for product {orderItem.ProductId} was not found.");
            }

            if (product.StockQuantity != inventory.AvailableStock)
            {
                throw new InvalidOperationException(
                    $"Stock mismatch detected for product {product.ProductId}.");
            }

            product.StockQuantity += orderItem.Quantity;
            inventory.AvailableStock += orderItem.Quantity;
            inventory.LastUpdated = DateTime.UtcNow;
        }

        order.OrderStatus = "Cancelled";

        if (order.PaymentStatus == "Paid")
        {
            order.PaymentStatus = "Refunded";

            if (order.Payment is not null)
            {
                order.Payment.PaymentStatus = "Refunded";
            }
        }
        else if (order.PaymentStatus == "Pending")
        {
            order.PaymentStatus = "Failed";

            if (order.Payment is not null)
            {
                order.Payment.PaymentStatus = "Failed";
            }
        }

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return true;
    }
}
