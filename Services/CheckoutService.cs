
using ECommerce.Api.Data;
using ECommerce.Api.DTOs.Order;
using ECommerce.Api.Interfaces;
using ECommerce.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.Services;

public class CheckoutService : ICheckoutService
{
    private readonly ApplicationDbContext _context;

    public CheckoutService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<CheckoutResponseDto> CheckoutAsync(
        int userId,
        CheckoutRequestDto request)
    {
        if (userId <= 0)
            throw new ArgumentException("Invalid user.");

        if (string.IsNullOrWhiteSpace(request.PaymentMethod))
            throw new ArgumentException("Payment method is required.");

        var paymentMethod = request.PaymentMethod.Trim();

        if (paymentMethod.Length > 30)
            throw new ArgumentException("Payment method cannot exceed 30 characters.");

        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        try
        {
            // 1. Find the logged-in user and associated customer.
            var user = await _context.Users
    .FirstOrDefaultAsync(u => u.UserId == userId);

            if (user == null || !user.IsActive)
                throw new ArgumentException("User not found or inactive.");

            if (user.CustomerId == null)
            {
                throw new ArgumentException(
                    "No customer account is associated with this user.");
            }

            var customer = await _context.Customers
                .FirstOrDefaultAsync(c => c.CustomerId == user.CustomerId.Value);

            if (customer == null || !customer.IsActive)
            {
                throw new ArgumentException(
                    "Customer account not found or inactive.");
            }

            // 2. Retrieve the user's cart and its products.
            var cart = await _context.Carts
    .Include(c => c.CartItems)
    .ThenInclude(ci => ci.Product)
    .ThenInclude(p => p!.Inventory)
    .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null || !cart.CartItems.Any())
                throw new InvalidOperationException("Your cart is empty.");

            // 3. Validate products and calculate the total.
            decimal totalAmount = 0;

            foreach (var item in cart.CartItems)
            {
                if (item.Product == null || !item.Product.IsActive)
                    throw new InvalidOperationException(
                        "One or more products are unavailable.");

                if (item.Quantity <= 0 ||
    item.Product.StockQuantity < item.Quantity ||
    item.Product.Inventory == null ||
    item.Product.Inventory.AvailableStock < item.Quantity)
                {
                    throw new InvalidOperationException(
                        $"Insufficient stock for {item.Product.ProductName}.");
                }

                totalAmount += item.Product.Price * item.Quantity;
            }

            // 4. Create the order.
            var order = new Order
            {
                CustomerId = user.CustomerId.Value,
                OrderDate = DateTime.UtcNow,
                TotalAmount = totalAmount,
                OrderStatus = "Placed",
                PaymentStatus = "Paid"
            };

            foreach (var item in cart.CartItems)
            {
                order.OrderItems.Add(new OrderItem
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = item.Product!.Price
                });

                // 5. Reduce product stock.
                item.Product.StockQuantity -= item.Quantity;
                item.Product.Inventory!.AvailableStock -= item.Quantity;

                item.Product.Inventory.LastUpdated = DateTime.UtcNow;
            }

            _context.Orders.Add(order);

            // 6. Simulate a successful payment.
            var payment = new Payment
            {
                Order = order,
                Amount = totalAmount,
                PaymentMethod = paymentMethod,
                PaymentStatus = "Paid",
                TransactionReference =
                    $"SIM-{Guid.NewGuid():N}",
                CreatedAt = DateTime.UtcNow,
                PaymentDate = DateTime.UtcNow
            };

            _context.Payments.Add(payment);

            // 7. Clear the cart.
            _context.CartItems.RemoveRange(cart.CartItems);

            // 8. Save all changes and commit the transaction.
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return new CheckoutResponseDto
            {
                OrderId = order.OrderId,
                CustomerId = order.CustomerId,
                OrderDate = order.OrderDate,
                TotalAmount = order.TotalAmount,
                OrderStatus = order.OrderStatus,
                PaymentStatus = order.PaymentStatus,
                PaymentId = payment.PaymentId,
                PaymentMethod = payment.PaymentMethod,
                TransactionReference =
                    payment.TransactionReference ?? string.Empty
            };
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}
