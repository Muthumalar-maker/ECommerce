using ECommerce.Api.Interfaces;
using ECommerce.Api.Models;

namespace ECommerce.Api.Services;

public class OrderItemService : IOrderItemService
{
    private readonly IOrderItemRepository _orderItemRepository;

    public OrderItemService(IOrderItemRepository orderItemRepository)
    {
        _orderItemRepository = orderItemRepository;
    }

    public Task<List<OrderItem>> GetAllAsync()
    {
        return _orderItemRepository.GetAllAsync();
    }

    public Task<OrderItem?> GetByIdAsync(int id)
    {
        return id <= 0
            ? Task.FromResult<OrderItem?>(null)
            : _orderItemRepository.GetByIdAsync(id);
    }

    public async Task<OrderItem> CreateAsync(OrderItem orderItem)
    {
        ValidateOrderItem(orderItem);
        orderItem.OrderItemId = 0;
        orderItem.Order = null;
        orderItem.Product = null;
        return await _orderItemRepository.CreateAsync(orderItem);
    }

    public async Task<bool> UpdateAsync(int id, OrderItem orderItem)
    {
        if (id <= 0)
        {
            return false;
        }

        if (id != orderItem.OrderItemId)
        {
            throw new ArgumentException("URL order item ID and body order item ID must match.");
        }

        ValidateOrderItem(orderItem);

        var existingItem = await _orderItemRepository.GetByIdAsync(id);
        if (existingItem is null)
        {
            return false;
        }

        if (existingItem.OrderId != orderItem.OrderId ||
            existingItem.ProductId != orderItem.ProductId)
        {
            throw new ArgumentException(
                "Changing the OrderId or ProductId of an existing order item is not supported.");
        }

        return await _orderItemRepository.UpdateAsync(id, orderItem.Quantity);
    }

    public Task<bool> DeleteAsync(int id)
    {
        return id <= 0
            ? Task.FromResult(false)
            : _orderItemRepository.DeleteAsync(id);
    }

    private static void ValidateOrderItem(OrderItem orderItem)
    {
        if (orderItem.OrderId <= 0)
        {
            throw new ArgumentException("OrderId must be greater than zero.");
        }

        if (orderItem.ProductId <= 0)
        {
            throw new ArgumentException("ProductId must be greater than zero.");
        }

        if (orderItem.Quantity <= 0)
        {
            throw new ArgumentException("Quantity must be greater than zero.");
        }
    }
}
