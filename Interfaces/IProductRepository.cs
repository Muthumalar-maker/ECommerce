
using ECommerce.Api.DTOs.Product;
using ECommerce.Api.Models;

namespace ECommerce.Api.Interfaces;

public interface IProductRepository
{
    Task<List<Product>> GetAllAsync();

    Task<ProductPagedResponseDto> SearchAsync(
        ProductSearchRequestDto request);

    Task<Product?> GetByIdAsync(int id);

    Task<Product> CreateAsync(Product product);

    Task<bool> UpdateAsync(Product product);

    Task<bool> DeleteAsync(int id);

    Task<bool> ExistsAsync(int id);

    Task<bool> CategoryExistsAsync(int categoryId);

    Task<bool> HasOrderItemsAsync(int productId);
}
