
using ECommerce.Api.DTOs;

namespace ECommerce.Api.Interfaces;

public interface ICategoryService
{
    Task<List<CategoryResponseDto>> GetAllAsync();

    Task<CategoryResponseDto?> GetByIdAsync(int id);

    Task<CategoryResponseDto> CreateAsync(CreateCategoryDto category);

    Task<bool> UpdateAsync(int id, UpdateCategoryDto category);

    Task<bool> DeleteAsync(int id);
}
