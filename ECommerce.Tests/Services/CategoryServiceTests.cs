using ECommerce.Api.Interfaces;
using ECommerce.Api.Models;
using ECommerce.Api.Services;
using Moq;

namespace ECommerce.Tests.Services;

public class CategoryServiceTests
{
    [Fact]
    public async Task CreateAsync_RejectsMissingName()
    {
        var repository = new Mock<ICategoryRepository>();
        var service = new CategoryService(repository.Object);

        await Assert.ThrowsAsync<ArgumentException>(() => service.CreateAsync(new Category()));
        repository.Verify(item => item.CreateAsync(It.IsAny<Category>()), Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_RejectsCategoryWithProducts()
    {
        var repository = new Mock<ICategoryRepository>();
        repository.Setup(item => item.ExistsAsync(1)).ReturnsAsync(true);
        repository.Setup(item => item.HasProductsAsync(1)).ReturnsAsync(true);
        var service = new CategoryService(repository.Object);

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.DeleteAsync(1));
    }
}
