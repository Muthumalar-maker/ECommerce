
using ECommerce.Api.Models;

namespace ECommerce.Api.Interfaces;

public interface ICategoryRepository
{
    Task<List<Category>> GetAllAsync();

    Task<Category?> GetByIdAsync(int id);

    Task<Category> CreateAsync(Category category);

    Task<bool> UpdateAsync(Category category);

    Task<bool> DeleteAsync(int id);

    Task<bool> ExistsAsync(int id);

    Task<bool> HasProductsAsync(int id);
}
