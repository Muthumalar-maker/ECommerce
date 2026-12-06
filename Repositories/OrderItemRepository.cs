using System.Data;
using ECommerce.Api.Data;
using ECommerce.Api.Interfaces;
using ECommerce.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.Repositories;

public class OrderItemRepository : IOrderItemRepository
{
    private readonly ApplicationDbContext _context;

    public OrderItemRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task<List<OrderItem>> GetAllAsync()
    {
        return _context.OrderItems
            .AsNoTracking()
            .Include(item => item.Product)
            .ToListAsync();
    }

    public Task<OrderItem?> GetByIdAsync(int id)
    {
        return _context.OrderItems
            .AsNoTracking()
            .Include(item => item.Product)
            .FirstOrDefaultAsync(item => item.OrderItemId == id);
    }

    public async Task<OrderItem> CreateAsync(OrderItem orderItem)
    {
        await using var transaction = await _context.Database
            .BeginTransactionAsync(IsolationLevel.Serializable);

        var order = await _context.Orders
            .FirstOrDefaultAsync(item => item.OrderId == orderItem.OrderId);
        if (order is null)
        {
            throw new KeyNotFoundException("Invalid OrderId. Order does not exist.");
        }

        var product = await _context.Products
            .FirstOrDefaultAsync(item => item.ProductId == orderItem.ProductId);
        if (product is null)
        {
            throw new KeyNotFoundException("Invalid ProductId. Product does not exist.");
        }

        if (product.StockQuantity < orderItem.Quantity)
        {
            throw new InvalidOperationException("Insufficient product stock.");
        }

        orderItem.OrderItemId = 0;
        orderItem.UnitPrice = product.Price;
        orderItem.Subtotal = orderItem.Quantity * product.Price;
        orderItem.Order = null;
        orderItem.Product = null;

        product.StockQuantity -= orderItem.Quantity;
        order.TotalAmount += orderItem.Subtotal.Value;

        _context.OrderItems.Add(orderItem);
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return orderItem;
    }

    public async Task<bool> UpdateAsync(int id, int quantity)
    {
        await using var transaction = await _context.Database
            .BeginTransactionAsync(IsolationLevel.Serializable);

        var existingItem = await _context.OrderItems
            .FirstOrDefaultAsync(item => item.OrderItemId == id);
        if (existingItem is null)
        {
            return false;
        }

        var product = await _context.Products
            .FirstOrDefaultAsync(item => item.ProductId == existingItem.ProductId);
        var order = await _context.Orders
            .FirstOrDefaultAsync(item => item.OrderId == existingItem.OrderId);

        if (product is null || order is null)
        {
            throw new KeyNotFoundException("Associated order or product was not found.");
        }

        var quantityDelta = quantity - existingItem.Quantity;
        if (quantityDelta > 0 && product.StockQuantity < quantityDelta)
        {
            throw new InvalidOperationException("Insufficient stock for the updated quantity.");
        }

        product.StockQuantity -= quantityDelta;
        var newSubtotal = quantity * product.Price;
        order.TotalAmount += newSubtotal - (existingItem.Subtotal ?? 0);
        existingItem.Quantity = quantity;
        existingItem.UnitPrice = product.Price;
        existingItem.Subtotal = newSubtotal;

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        await using var transaction = await _context.Database
            .BeginTransactionAsync(IsolationLevel.Serializable);

        var existingItem = await _context.OrderItems
            .FirstOrDefaultAsync(item => item.OrderItemId == id);
        if (existingItem is null)
        {
            return false;
        }

        var product = await _context.Products
            .FirstOrDefaultAsync(item => item.ProductId == existingItem.ProductId);
        var order = await _context.Orders
            .FirstOrDefaultAsync(item => item.OrderId == existingItem.OrderId);

        if (product is null || order is null)
        {
            throw new KeyNotFoundException("Associated order or product was not found.");
        }

        product.StockQuantity += existingItem.Quantity;
        order.TotalAmount -= existingItem.Subtotal ?? 0;
        if (order.TotalAmount < 0)
        {
            order.TotalAmount = 0;
        }

        _context.OrderItems.Remove(existingItem);
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
        return true;
    }
}
