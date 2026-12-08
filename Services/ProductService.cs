
using ECommerce.Api.DTOs.Product;
using ECommerce.Api.Interfaces;
using ECommerce.Api.Models;

namespace ECommerce.Api.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;

    public ProductService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<List<ProductResponseDto>> GetAllAsync()
    {
        var products = await _productRepository.GetAllAsync();

        return products.Select(MapToResponse).ToList();
    }

    public async Task<ProductResponseDto?> GetByIdAsync(int id)
    {
        if (id <= 0)
            return null;

        var product = await _productRepository.GetByIdAsync(id);

        return product is null ? null : MapToResponse(product);
    }

    public async Task<ProductResponseDto> CreateAsync(CreateProductDto dto)
    {
        ValidateProduct(dto.ProductName, dto.Description,
            dto.Price, dto.StockQuantity, dto.CategoryId);

        if (!await _productRepository.CategoryExistsAsync(dto.CategoryId))
            throw new ArgumentException("Invalid CategoryId. Category does not exist.");

        var product = new Product
        {
            ProductName = dto.ProductName.Trim(),
            Description = dto.Description,
            Price = dto.Price,
            StockQuantity = dto.StockQuantity,
            CategoryId = dto.CategoryId,
            IsActive = dto.IsActive
        };

        var createdProduct = await _productRepository.CreateAsync(product);

        var savedProduct = await _productRepository.GetByIdAsync(
            createdProduct.ProductId);

        return MapToResponse(savedProduct ?? createdProduct);
    }

    public async Task<bool> UpdateAsync(int id, UpdateProductDto dto)
    {
        if (id <= 0)
            return false;

        ValidateProduct(dto.ProductName, dto.Description,
            dto.Price, dto.StockQuantity, dto.CategoryId);

        var existingProduct = await _productRepository.GetByIdAsync(id);

        if (existingProduct is null)
            return false;

        if (!await _productRepository.CategoryExistsAsync(dto.CategoryId))
            throw new ArgumentException("Invalid CategoryId. Category does not exist.");

        existingProduct.ProductName = dto.ProductName.Trim();
        existingProduct.Description = dto.Description;
        existingProduct.Price = dto.Price;
        existingProduct.StockQuantity = dto.StockQuantity;
        existingProduct.CategoryId = dto.CategoryId;
        existingProduct.IsActive = dto.IsActive;

        return await _productRepository.UpdateAsync(existingProduct);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        if (id <= 0 || !await _productRepository.ExistsAsync(id))
            return false;

        if (await _productRepository.HasOrderItemsAsync(id))
        {
            throw new InvalidOperationException(
                "Cannot delete this product because it is associated with existing orders.");
        }

        return await _productRepository.DeleteAsync(id);
    }

    private static void ValidateProduct(
        string productName,
        string? description,
        decimal price,
        int stockQuantity,
        int categoryId)
    {
        if (string.IsNullOrWhiteSpace(productName))
            throw new ArgumentException("Product name is required.");

        if (productName.Length > 150)
            throw new ArgumentException("Product name cannot exceed 150 characters.");

        if (description?.Length > 500)
            throw new ArgumentException("Description cannot exceed 500 characters.");

        if (price <= 0)
            throw new ArgumentException("Product price must be greater than zero.");

        if (stockQuantity < 0)
            throw new ArgumentException("Stock quantity cannot be negative.");

        if (categoryId <= 0)
            throw new ArgumentException("CategoryId must be greater than zero.");
    }

    private static ProductResponseDto MapToResponse(Product product)
    {
        return new ProductResponseDto
        {
            ProductId = product.ProductId,
            ProductName = product.ProductName,
            Description = product.Description,
            Price = product.Price,
            StockQuantity = product.StockQuantity,
            CategoryId = product.CategoryId,
            CategoryName = product.Category?.CategoryName,
            IsActive = product.IsActive
        };
    }
}
