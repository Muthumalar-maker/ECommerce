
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
            throw new KeyNotFoundException("Order does not exist.");
        }

        if (order.OrderStatus != "Placed" ||
            order.PaymentStatus != "Paid")
        {
            throw new InvalidOperationException(
                "Order items can only be added to placed, paid orders.");
        }

        var product = await _context.Products
            .FirstOrDefaultAsync(item => item.ProductId == orderItem.ProductId);

        if (product is null)
        {
            throw new KeyNotFoundException("Product does not exist.");
        }

        var inventory = await _context.Inventories
            .FirstOrDefaultAsync(item => item.ProductId == product.ProductId);

        if (inventory is null)
        {
            throw new InvalidOperationException(
                "Inventory record does not exist for this product.");
        }

        if (orderItem.Quantity <= 0)
        {
            throw new ArgumentException(
                "Quantity must be greater than zero.");
        }

        if (product.StockQuantity != inventory.AvailableStock)
        {
            throw new InvalidOperationException(
                "Product and inventory stock are inconsistent.");
        }

        if (product.StockQuantity < orderItem.Quantity)
        {
            throw new InvalidOperationException("Insufficient product stock.");
        }

        orderItem.OrderItemId = 0;
        orderItem.UnitPrice = product.Price;
        orderItem.Order = null;
        orderItem.Product = null;

        var subtotal = orderItem.Quantity * product.Price;

        product.StockQuantity -= orderItem.Quantity;
        inventory.AvailableStock -= orderItem.Quantity;
        inventory.LastUpdated = DateTime.UtcNow;

        order.TotalAmount += subtotal;

        _context.OrderItems.Add(orderItem);

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return orderItem;
    }

    public async Task<bool> UpdateAsync(int id, int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentException(
                "Quantity must be greater than zero.");
        }

        await using var transaction = await _context.Database
            .BeginTransactionAsync(IsolationLevel.Serializable);

        var existingItem = await _context.OrderItems
            .FirstOrDefaultAsync(item => item.OrderItemId == id);

        if (existingItem is null)
        {
            return false;
        }

        var order = await _context.Orders
            .FirstOrDefaultAsync(item => item.OrderId == existingItem.OrderId);

        if (order is null)
        {
            throw new KeyNotFoundException("Order does not exist.");
        }

        if (order.OrderStatus != "Placed" ||
            order.PaymentStatus != "Paid")
        {
            throw new InvalidOperationException(
                "Only placed, paid orders can be modified.");
        }

        var product = await _context.Products
            .FirstOrDefaultAsync(item => item.ProductId == existingItem.ProductId);

        if (product is null)
        {
            throw new KeyNotFoundException("Product does not exist.");
        }

        var inventory = await _context.Inventories
            .FirstOrDefaultAsync(item => item.ProductId == product.ProductId);

        if (inventory is null)
        {
            throw new InvalidOperationException(
                "Inventory record does not exist.");
        }

        if (product.StockQuantity != inventory.AvailableStock)
        {
            throw new InvalidOperationException(
                "Product and inventory stock are inconsistent.");
        }

        var quantityDelta = quantity - existingItem.Quantity;

        if (quantityDelta > 0 &&
            product.StockQuantity < quantityDelta)
        {
            throw new InvalidOperationException(
                "Insufficient stock for the updated quantity.");
        }

        product.StockQuantity -= quantityDelta;
        inventory.AvailableStock -= quantityDelta;
        inventory.LastUpdated = DateTime.UtcNow;

        var oldSubtotal =
            existingItem.Quantity * existingItem.UnitPrice;

        var newSubtotal =
            quantity * product.Price;

        order.TotalAmount += newSubtotal - oldSubtotal;

        existingItem.Quantity = quantity;
        existingItem.UnitPrice = product.Price;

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

        var order = await _context.Orders
            .FirstOrDefaultAsync(item => item.OrderId == existingItem.OrderId);

        if (order is null)
        {
            throw new KeyNotFoundException("Order does not exist.");
        }

        if (order.OrderStatus != "Placed" ||
            order.PaymentStatus != "Paid")
        {
            throw new InvalidOperationException(
                "Only placed, paid orders can be modified.");
        }

        var product = await _context.Products
            .FirstOrDefaultAsync(item => item.ProductId == existingItem.ProductId);

        if (product is null)
        {
            throw new KeyNotFoundException("Product does not exist.");
        }

        var inventory = await _context.Inventories
            .FirstOrDefaultAsync(item => item.ProductId == product.ProductId);

        if (inventory is null)
        {
            throw new InvalidOperationException(
                "Inventory record does not exist.");
        }

        if (product.StockQuantity != inventory.AvailableStock)
        {
            throw new InvalidOperationException(
                "Product and inventory stock are inconsistent.");
        }

        var subtotal =
            existingItem.Quantity * existingItem.UnitPrice;

        product.StockQuantity += existingItem.Quantity;
        inventory.AvailableStock += existingItem.Quantity;
        inventory.LastUpdated = DateTime.UtcNow;

        order.TotalAmount -= subtotal;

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
