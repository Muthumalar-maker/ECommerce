using ECommerce.Api.Interfaces;
using ECommerce.Api.Models;
using ECommerce.Api.Services;
using Moq;

namespace ECommerce.Tests.Services;

public class OrderServiceTests
{
    [Fact]
    public async Task CreateAsync_RejectsUnsupportedOrderStatus()
    {
        var repository = new Mock<IOrderRepository>();
        var service = new OrderService(repository.Object);

        var exception = await Assert.ThrowsAsync<ArgumentException>(() => service.CreateAsync(new Order
        {
            CustomerId = 1,
            OrderStatus = "Shipped",
            PaymentStatus = "Pending"
        }));

        Assert.Contains("Placed, Completed, Cancelled", exception.Message);
        repository.Verify(item => item.CustomerExistsAsync(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_RejectsUnsupportedPaymentStatus()
    {
        var repository = new Mock<IOrderRepository>();
        var service = new OrderService(repository.Object);

        var exception = await Assert.ThrowsAsync<ArgumentException>(() => service.CreateAsync(new Order
        {
            CustomerId = 1,
            OrderStatus = "Placed",
            PaymentStatus = "Unpaid"
        }));

        Assert.Contains("Pending, Paid, Failed, Refunded", exception.Message);
        repository.Verify(item => item.CustomerExistsAsync(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_RejectsMissingCustomer()
    {
        var repository = new Mock<IOrderRepository>();
        repository.Setup(item => item.CustomerExistsAsync(1)).ReturnsAsync(false);
        var service = new OrderService(repository.Object);

        await Assert.ThrowsAsync<ArgumentException>(() => service.CreateAsync(new Order
        {
            CustomerId = 1,
            OrderStatus = "Placed",
            PaymentStatus = "Pending",
            TotalAmount = 100
        }));
    }

    [Fact]
    public async Task CreateAsync_ResetsClientSuppliedTotal()
    {
        var repository = new Mock<IOrderRepository>();
        repository.Setup(item => item.CustomerExistsAsync(1)).ReturnsAsync(true);
        repository.Setup(item => item.CreateAsync(It.IsAny<Order>()))
            .ReturnsAsync((Order order) => order);
        var service = new OrderService(repository.Object);

        var order = await service.CreateAsync(new Order
        {
            CustomerId = 1,
            OrderStatus = "Placed",
            PaymentStatus = "Pending",
            TotalAmount = 100
        });

        Assert.Equal(0, order.TotalAmount);
    }
}
