
using ECommerce.Api.Interfaces;
using ECommerce.Api.Models;

namespace ECommerce.Api.Services;

public class OrderService : IOrderService
{
    private static readonly HashSet<string> AllowedOrderStatuses =
        new(StringComparer.Ordinal)
        {
            "Placed",
            "Completed",
            "Cancelled"
        };

    private static readonly HashSet<string> AllowedPaymentStatuses =
        new(StringComparer.Ordinal)
        {
            "Pending",
            "Paid",
            "Failed",
            "Refunded"
        };

    private readonly IOrderRepository _orderRepository;

    public OrderService(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public Task<List<Order>> GetAllAsync()
    {
        return _orderRepository.GetAllAsync();
    }

    public Task<Order?> GetByIdAsync(int id)
    {
        return id <= 0
            ? Task.FromResult<Order?>(null)
            : _orderRepository.GetByIdAsync(id);
    }

    public async Task<Order> CreateAsync(Order order)
    {
        ValidateOrder(order);

        if (order.OrderStatus.Trim() != "Placed")
        {
            throw new ArgumentException(
                "New orders must have Placed status.");
        }

        if (!await _orderRepository.CustomerExistsAsync(order.CustomerId))
        {
            throw new ArgumentException(
                "Invalid CustomerId. Customer does not exist.");
        }

        order.OrderId = 0;
        order.OrderDate = DateTime.UtcNow;
        order.TotalAmount = 0;
        order.OrderStatus = "Placed";
        order.PaymentStatus = order.PaymentStatus.Trim();
        order.Customer = null;
        order.Payment = null;
        order.OrderItems = new List<OrderItem>();

        return await _orderRepository.CreateAsync(order);
    }

    public async Task<bool> UpdateAsync(int id, Order order)
    {
        if (id <= 0)
        {
            return false;
        }

        if (id != order.OrderId)
        {
            throw new ArgumentException(
                "URL order ID and body order ID must match.");
        }

        ValidateOrder(order);

        var existingOrder = await _orderRepository.GetByIdAsync(id);

        if (existingOrder is null)
        {
            return false;
        }

        if (existingOrder.OrderStatus == "Cancelled" ||
            existingOrder.OrderStatus == "Completed")
        {
            throw new InvalidOperationException(
                "Cancelled or completed orders cannot be modified.");
        }

        if (order.OrderStatus.Trim() != existingOrder.OrderStatus)
        {
            throw new InvalidOperationException(
                "Order status changes must use the dedicated workflow.");
        }

        if (order.PaymentStatus.Trim() != existingOrder.PaymentStatus)
        {
            throw new InvalidOperationException(
                "Payment status cannot be changed through order update.");
        }

        if (!await _orderRepository.CustomerExistsAsync(order.CustomerId))
        {
            throw new ArgumentException(
                "Invalid CustomerId. Customer does not exist.");
        }

        existingOrder.CustomerId = order.CustomerId;

        return await _orderRepository.UpdateAsync(existingOrder);
    }

    public async Task<bool> CancelAsync(int id)
    {
        if (id <= 0)
        {
            return false;
        }

        return await _orderRepository.CancelAsync(id);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        if (id <= 0 || !await _orderRepository.ExistsAsync(id))
        {
            return false;
        }

        if (await _orderRepository.HasOrderItemsAsync(id))
        {
            throw new InvalidOperationException(
                "Cannot delete this order because order items are associated with it.");
        }

        return await _orderRepository.DeleteAsync(id);
    }

    private static void ValidateOrder(Order order)
    {
        if (order.CustomerId <= 0)
        {
            throw new ArgumentException(
                "CustomerId must be greater than zero.");
        }

        if (string.IsNullOrWhiteSpace(order.OrderStatus))
        {
            throw new ArgumentException("Order status is required.");
        }

        if (order.OrderStatus.Length > 20)
        {
            throw new ArgumentException(
                "Order status cannot exceed 20 characters.");
        }

        if (!AllowedOrderStatuses.Contains(order.OrderStatus.Trim()))
        {
            throw new ArgumentException(
                "Order status must be one of: Placed, Completed, Cancelled.");
        }

        if (string.IsNullOrWhiteSpace(order.PaymentStatus))
        {
            throw new ArgumentException("Payment status is required.");
        }

        if (order.PaymentStatus.Length > 20)
        {
            throw new ArgumentException(
                "Payment status cannot exceed 20 characters.");
        }

        if (!AllowedPaymentStatuses.Contains(order.PaymentStatus.Trim()))
        {
            throw new ArgumentException(
                "Payment status must be one of: Pending, Paid, Failed, Refunded.");
        }
    }
}
