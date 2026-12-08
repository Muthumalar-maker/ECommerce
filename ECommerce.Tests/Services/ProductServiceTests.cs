
using ECommerce.Api.DTOs.Product;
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

        var dto = new CreateProductDto
        {
            ProductName = "Keyboard",
            Price = 0,
            CategoryId = 1
        };

        await Assert.ThrowsAsync<ArgumentException>(
            () => service.CreateAsync(dto));
    }

    [Fact]
    public async Task CreateAsync_RejectsMissingCategory()
    {
        var repository = new Mock<IProductRepository>();

        repository
            .Setup(item => item.CategoryExistsAsync(1))
            .ReturnsAsync(false);

        var service = new ProductService(repository.Object);

        var dto = new CreateProductDto
        {
            ProductName = "Keyboard",
            Price = 20,
            CategoryId = 1
        };

        await Assert.ThrowsAsync<ArgumentException>(
            () => service.CreateAsync(dto));
    }

    [Fact]
    public async Task CreateAsync_CreatesProductSuccessfully()
    {
        var repository = new Mock<IProductRepository>();

        repository
            .Setup(item => item.CategoryExistsAsync(1))
            .ReturnsAsync(true);

        repository
            .Setup(item => item.CreateAsync(It.IsAny<Product>()))
            .ReturnsAsync((Product product) =>
            {
                product.ProductId = 10;
                return product;
            });

        var service = new ProductService(repository.Object);

        var dto = new CreateProductDto
        {
            ProductName = " Keyboard ",
            Description = "Wireless keyboard",
            Price = 50,
            StockQuantity = 10,
            CategoryId = 1,
            IsActive = true
        };

        var result = await service.CreateAsync(dto);

        Assert.Equal(10, result.ProductId);
        Assert.Equal("Keyboard", result.ProductName);
        Assert.Equal(50, result.Price);
        Assert.Equal(1, result.CategoryId);

        repository.Verify(
            item => item.CreateAsync(It.IsAny<Product>()),
            Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNullForInvalidId()
    {
        var repository = new Mock<IProductRepository>();
        var service = new ProductService(repository.Object);

        var result = await service.GetByIdAsync(0);

        Assert.Null(result);

        repository.Verify(
            item => item.GetByIdAsync(It.IsAny<int>()),
            Times.Never);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsProductResponse()
    {
        var repository = new Mock<IProductRepository>();

        repository
            .Setup(item => item.GetByIdAsync(1))
            .ReturnsAsync(new Product
            {
                ProductId = 1,
                ProductName = "Laptop",
                Price = 55000,
                StockQuantity = 10,
                CategoryId = 1,
                Category = new Category
                {
                    CategoryId = 1,
                    CategoryName = "Electronics"
                }
            });

        var service = new ProductService(repository.Object);

        var result = await service.GetByIdAsync(1);

        Assert.NotNull(result);
        Assert.Equal("Laptop", result.ProductName);
        Assert.Equal("Electronics", result.CategoryName);
    }

    [Fact]
    public async Task DeleteAsync_RejectsProductReferencedByOrderItem()
    {
        var repository = new Mock<IProductRepository>();

        repository
            .Setup(item => item.ExistsAsync(1))
            .ReturnsAsync(true);

        repository
            .Setup(item => item.HasOrderItemsAsync(1))
            .ReturnsAsync(true);

        var service = new ProductService(repository.Object);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.DeleteAsync(1));
    }
}
