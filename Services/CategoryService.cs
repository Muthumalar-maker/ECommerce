
using ECommerce.Api.Interfaces;
using ECommerce.Api.Models;

namespace ECommerce.Api.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;

    public CategoryService(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    // Get all categories
    public async Task<List<Category>> GetAllAsync()
    {
        return await _categoryRepository.GetAllAsync();
    }

    // Get category by ID
    public async Task<Category?> GetByIdAsync(int id)
    {
        if (id <= 0)
        {
            return null;
        }

        return await _categoryRepository.GetByIdAsync(id);
    }

    // Create a new category
    public async Task<Category> CreateAsync(Category category)
    {
        if (string.IsNullOrWhiteSpace(category.CategoryName))
        {
            throw new ArgumentException("Category name is required.");
        }

        if (category.CategoryName.Length > 100)
        {
            throw new ArgumentException(
                "Category name cannot exceed 100 characters.");
        }

        if (category.Description?.Length > 300)
        {
            throw new ArgumentException(
                "Description cannot exceed 300 characters.");
        }

        category.CategoryId = 0;
        category.CategoryName = category.CategoryName.Trim();

        category.Products = new List<Product>();

        return await _categoryRepository.CreateAsync(category);
    }

    // Update an existing category
    public async Task<bool> UpdateAsync(int id, Category category)
    {
        if (id <= 0)
        {
            return false;
        }

        if (id != category.CategoryId)
        {
            throw new ArgumentException(
                "URL category ID and body category ID must match.");
        }

        if (string.IsNullOrWhiteSpace(category.CategoryName))
        {
            throw new ArgumentException("Category name is required.");
        }

        if (category.CategoryName.Length > 100)
        {
            throw new ArgumentException(
                "Category name cannot exceed 100 characters.");
        }

        if (category.Description?.Length > 300)
        {
            throw new ArgumentException(
                "Description cannot exceed 300 characters.");
        }

        var existingCategory =
            await _categoryRepository.GetByIdAsync(id);

        if (existingCategory == null)
        {
            return false;
        }

        existingCategory.CategoryName = category.CategoryName.Trim();
        existingCategory.Description = category.Description;
        existingCategory.IsActive = category.IsActive;

        return await _categoryRepository.UpdateAsync(existingCategory);
    }

    // Delete a category
    public async Task<bool> DeleteAsync(int id)
    {
        if (id <= 0)
        {
            return false;
        }

        var exists = await _categoryRepository.ExistsAsync(id);

        if (!exists)
        {
            return false;
        }

        var hasProducts =
            await _categoryRepository.HasProductsAsync(id);

        if (hasProducts)
        {
            throw new InvalidOperationException(
                "Cannot delete this category because products are associated with it.");
        }

        return await _categoryRepository.DeleteAsync(id);
    }
}
