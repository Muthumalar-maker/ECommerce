
using ECommerce.Api.Models;

namespace ECommerce.Api.Interfaces;

public interface ICategoryService
{
    // Get all categories
    Task<List<Category>> GetAllAsync();

    // Get category by ID
    Task<Category?> GetByIdAsync(int id);

    // Create a category
    Task<Category> CreateAsync(Category category);

    // Update a category
    Task<bool> UpdateAsync(int id, Category category);

    // Delete a category
    Task<bool> DeleteAsync(int id);
}
