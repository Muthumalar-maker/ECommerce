
using ECommerce.Api.DTOs.Product;

namespace ECommerce.Api.Interfaces;

public interface IProductService
{
    Task<List<ProductResponseDto>> GetAllAsync();

    Task<ProductPagedResponseDto> SearchAsync(
        ProductSearchRequestDto request);

    Task<ProductResponseDto?> GetByIdAsync(int id);

    Task<ProductResponseDto> CreateAsync(CreateProductDto product);

    Task<bool> UpdateAsync(int id, UpdateProductDto product);

    Task<bool> DeleteAsync(int id);
}
