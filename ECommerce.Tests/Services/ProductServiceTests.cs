using ECommerce.Api.Interfaces;
using ECommerce.Api.Models;
using ECommerce.Api.Services;
using Moq;

namespace ECommerce.Tests.Services;

public class ProductServiceTests
{
    [Fact]
    public async Task CreateAsync_RejectsInvalidPrice()
    {
        var repository = new Mock<IProductRepository>();
        var service = new ProductService(repository.Object);

        await Assert.ThrowsAsync<ArgumentException>(() => service.CreateAsync(new Product
        {
            ProductName = "Keyboard",
            Price = 0,
            CategoryId = 1
        }));
    }

    [Fact]
    public async Task CreateAsync_RejectsMissingCategory()
    {
        var repository = new Mock<IProductRepository>();
        repository.Setup(item => item.CategoryExistsAsync(1)).ReturnsAsync(false);
        var service = new ProductService(repository.Object);

        await Assert.ThrowsAsync<ArgumentException>(() => service.CreateAsync(new Product
        {
            ProductName = "Keyboard",
            Price = 20,
            CategoryId = 1
        }));
    }

    [Fact]
    public async Task DeleteAsync_RejectsProductReferencedByOrderItem()
    {
        var repository = new Mock<IProductRepository>();
        repository.Setup(item => item.ExistsAsync(1)).ReturnsAsync(true);
        repository.Setup(item => item.HasOrderItemsAsync(1)).ReturnsAsync(true);
        var service = new ProductService(repository.Object);

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.DeleteAsync(1));
    }
}
