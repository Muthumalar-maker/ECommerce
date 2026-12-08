using ECommerce.Api.Controllers;
using ECommerce.Api.Interfaces;
using ECommerce.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace ECommerce.Tests.Controllers;

public class OrdersControllerTests
{
    [Fact]
    public async Task CreateOrder_ReturnsBadRequestWhenServiceRejectsStatus()
    {
        const string message = "Order status must be one of: Placed, Completed, Cancelled.";
        var service = new Mock<IOrderService>();
        service
            .Setup(item => item.CreateAsync(It.IsAny<Order>()))
            .ThrowsAsync(new ArgumentException(message));
        var controller = new OrdersController(service.Object);

        var result = await controller.CreateOrder(new Order
        {
            CustomerId = 1,
            OrderStatus = "Shipped",
            PaymentStatus = "Pending"
        });

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Contains(message, badRequest.Value!.ToString());
    }
}
