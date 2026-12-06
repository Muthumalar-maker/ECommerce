using ECommerce.Api.Interfaces;
using ECommerce.Api.Models;
using ECommerce.Api.Services;
using Moq;

namespace ECommerce.Tests.Services;

public class OrderItemServiceTests
{
    [Fact]
    public async Task CreateAsync_RejectsNonPositiveQuantity()
    {
        var repository = new Mock<IOrderItemRepository>();
        var service = new OrderItemService(repository.Object);

        await Assert.ThrowsAsync<ArgumentException>(() => service.CreateAsync(new OrderItem
        {
            OrderId = 1,
            ProductId = 1,
            Quantity = 0
        }));
    }

    [Fact]
    public async Task UpdateAsync_RejectsChangingOrderOrProduct()
    {
        var repository = new Mock<IOrderItemRepository>();
        repository.Setup(item => item.GetByIdAsync(1)).ReturnsAsync(new OrderItem
        {
            OrderItemId = 1,
            OrderId = 1,
            ProductId = 1,
            Quantity = 1
        });
        var service = new OrderItemService(repository.Object);

        await Assert.ThrowsAsync<ArgumentException>(() => service.UpdateAsync(1, new OrderItem
        {
            OrderItemId = 1,
            OrderId = 2,
            ProductId = 1,
            Quantity = 2
        }));
    }
}
