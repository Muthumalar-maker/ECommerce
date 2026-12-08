
using ECommerce.Api.DTOs;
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
    public async Task<List<CategoryResponseDto>> GetAllAsync()
    {
        var categories = await _categoryRepository.GetAllAsync();

        return categories.Select(MapToDto).ToList();
    }

    // Get category by ID
    public async Task<CategoryResponseDto?> GetByIdAsync(int id)
    {
        if (id <= 0)
        {
            return null;
        }

        var category = await _categoryRepository.GetByIdAsync(id);

        return category == null ? null : MapToDto(category);
    }

    // Create a category
    public async Task<CategoryResponseDto> CreateAsync(
        CreateCategoryDto dto)
    {
        ValidateCategory(dto.CategoryName, dto.Description);

        var category = new Category
        {
            CategoryName = dto.CategoryName.Trim(),
            Description = dto.Description,
            IsActive = dto.IsActive,
            Products = new List<Product>()
        };

        var created = await _categoryRepository.CreateAsync(category);

        return MapToDto(created);
    }

    // Update a category
    public async Task<bool> UpdateAsync(
        int id,
        UpdateCategoryDto dto)
    {
        if (id <= 0)
        {
            return false;
        }

        ValidateCategory(dto.CategoryName, dto.Description);

        var existing = await _categoryRepository.GetByIdAsync(id);

        if (existing == null)
        {
            return false;
        }

        existing.CategoryName = dto.CategoryName.Trim();
        existing.Description = dto.Description;
        existing.IsActive = dto.IsActive;

        return await _categoryRepository.UpdateAsync(existing);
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

    // Category validation
    private static void ValidateCategory(
        string categoryName,
        string? description)
    {
        if (string.IsNullOrWhiteSpace(categoryName))
        {
            throw new ArgumentException("Category name is required.");
        }

        if (categoryName.Trim().Length > 100)
        {
            throw new ArgumentException(
                "Category name cannot exceed 100 characters.");
        }

        if (description?.Length > 300)
        {
            throw new ArgumentException(
                "Description cannot exceed 300 characters.");
        }
    }

    // Convert Category entity into response DTO
    private static CategoryResponseDto MapToDto(Category category)
    {
        return new CategoryResponseDto
        {
            CategoryId = category.CategoryId,
            CategoryName = category.CategoryName,
            Description = category.Description,
            IsActive = category.IsActive
        };
    }
}
