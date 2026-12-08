
using ECommerce.Api.DTOs;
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

        await Assert.ThrowsAsync<ArgumentException>(
            () => service.CreateAsync(new CreateCategoryDto()));

        repository.Verify(
            item => item.CreateAsync(It.IsAny<Category>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateAsync_CreatesCategorySuccessfully()
    {
        var repository = new Mock<ICategoryRepository>();

        repository.Setup(item => item.CreateAsync(It.IsAny<Category>()))
            .ReturnsAsync((Category category) =>
            {
                category.CategoryId = 1;
                return category;
            });

        var service = new CategoryService(repository.Object);

        var result = await service.CreateAsync(new CreateCategoryDto
        {
            CategoryName = " Electronics ",
            Description = "Electronic devices",
            IsActive = true
        });

        Assert.Equal(1, result.CategoryId);
        Assert.Equal("Electronics", result.CategoryName);
        Assert.Equal("Electronic devices", result.Description);

        repository.Verify(
            item => item.CreateAsync(It.IsAny<Category>()),
            Times.Once);
    }

    [Fact]
    public async Task CreateAsync_RejectsNameLongerThan100Characters()
    {
        var repository = new Mock<ICategoryRepository>();
        var service = new CategoryService(repository.Object);

        var dto = new CreateCategoryDto
        {
            CategoryName = new string('A', 101)
        };

        await Assert.ThrowsAsync<ArgumentException>(
            () => service.CreateAsync(dto));
    }

    [Fact]
    public async Task CreateAsync_RejectsDescriptionLongerThan300Characters()
    {
        var repository = new Mock<ICategoryRepository>();
        var service = new CategoryService(repository.Object);

        var dto = new CreateCategoryDto
        {
            CategoryName = "Electronics",
            Description = new string('A', 301)
        };

        await Assert.ThrowsAsync<ArgumentException>(
            () => service.CreateAsync(dto));
    }

    [Fact]
    public async Task GetAllAsync_ReturnsCategories()
    {
        var repository = new Mock<ICategoryRepository>();

        repository.Setup(item => item.GetAllAsync())
            .ReturnsAsync(new List<Category>
            {
                new Category
                {
                    CategoryId = 1,
                    CategoryName = "Electronics",
                    IsActive = true
                },
                new Category
                {
                    CategoryId = 2,
                    CategoryName = "Accessories",
                    IsActive = true
                }
            });

        var service = new CategoryService(repository.Object);

        var result = await service.GetAllAsync();

        Assert.Equal(2, result.Count);
        Assert.Equal("Electronics", result[0].CategoryName);
        Assert.Equal("Accessories", result[1].CategoryName);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsCategory()
    {
        var repository = new Mock<ICategoryRepository>();

        repository.Setup(item => item.GetByIdAsync(1))
            .ReturnsAsync(new Category
            {
                CategoryId = 1,
                CategoryName = "Electronics",
                IsActive = true
            });

        var service = new CategoryService(repository.Object);

        var result = await service.GetByIdAsync(1);

        Assert.NotNull(result);
        Assert.Equal(1, result.CategoryId);
        Assert.Equal("Electronics", result.CategoryName);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNullForInvalidId()
    {
        var repository = new Mock<ICategoryRepository>();
        var service = new CategoryService(repository.Object);

        var result = await service.GetByIdAsync(0);

        Assert.Null(result);
        repository.Verify(
            item => item.GetByIdAsync(It.IsAny<int>()),
            Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_UpdatesCategorySuccessfully()
    {
        var existingCategory = new Category
        {
            CategoryId = 1,
            CategoryName = "Electronics",
            IsActive = true
        };

        var repository = new Mock<ICategoryRepository>();

        repository.Setup(item => item.GetByIdAsync(1))
            .ReturnsAsync(existingCategory);

        repository.Setup(item => item.UpdateAsync(existingCategory))
            .ReturnsAsync(true);

        var service = new CategoryService(repository.Object);

        var result = await service.UpdateAsync(1, new UpdateCategoryDto
        {
            CategoryName = "Electronic Devices",
            Description = "Updated description",
            IsActive = false
        });

        Assert.True(result);
        Assert.Equal("Electronic Devices", existingCategory.CategoryName);
        Assert.False(existingCategory.IsActive);
    }

    [Fact]
    public async Task UpdateAsync_ReturnsFalseWhenCategoryDoesNotExist()
    {
        var repository = new Mock<ICategoryRepository>();

        repository.Setup(item => item.GetByIdAsync(999))
            .ReturnsAsync((Category?)null);

        var service = new CategoryService(repository.Object);

        var result = await service.UpdateAsync(999, new UpdateCategoryDto
        {
            CategoryName = "New Category"
        });

        Assert.False(result);
    }

    [Fact]
    public async Task DeleteAsync_RejectsCategoryWithProducts()
    {
        var repository = new Mock<ICategoryRepository>();

        repository.Setup(item => item.ExistsAsync(1))
            .ReturnsAsync(true);

        repository.Setup(item => item.HasProductsAsync(1))
            .ReturnsAsync(true);

        var service = new CategoryService(repository.Object);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.DeleteAsync(1));

        repository.Verify(
            item => item.DeleteAsync(1),
            Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_DeletesCategoryWithoutProducts()
    {
        var repository = new Mock<ICategoryRepository>();

        repository.Setup(item => item.ExistsAsync(2))
            .ReturnsAsync(true);

        repository.Setup(item => item.HasProductsAsync(2))
            .ReturnsAsync(false);

        repository.Setup(item => item.DeleteAsync(2))
            .ReturnsAsync(true);

        var service = new CategoryService(repository.Object);

        var result = await service.DeleteAsync(2);

        Assert.True(result);
    }
}
