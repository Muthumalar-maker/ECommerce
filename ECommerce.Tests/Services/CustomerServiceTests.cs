using ECommerce.Api.Interfaces;
using ECommerce.Api.Models;
using ECommerce.Api.Services;
using Moq;

namespace ECommerce.Tests.Services;

public class CustomerServiceTests
{
    [Fact]
    public async Task CreateAsync_RejectsDuplicateEmail()
    {
        var repository = new Mock<ICustomerRepository>();
        repository.Setup(item => item.EmailExistsAsync("user@example.com", null)).ReturnsAsync(true);
        var service = new CustomerService(repository.Object);

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateAsync(new Customer
        {
            FullName = "User",
            Email = "USER@example.com"
        }));
    }

    [Fact]
    public async Task CreateAsync_RejectsInvalidEmail()
    {
        var repository = new Mock<ICustomerRepository>();
        var service = new CustomerService(repository.Object);

        await Assert.ThrowsAsync<ArgumentException>(() => service.CreateAsync(new Customer
        {
            FullName = "User",
            Email = "not-an-email"
        }));
    }
}
