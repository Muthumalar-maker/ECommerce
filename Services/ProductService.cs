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

    public Task<List<Product>> GetAllAsync()
    {
        return _productRepository.GetAllAsync();
    }

    public Task<Product?> GetByIdAsync(int id)
    {
        return id <= 0
            ? Task.FromResult<Product?>(null)
            : _productRepository.GetByIdAsync(id);
    }

    public async Task<Product> CreateAsync(Product product)
    {
        ValidateProduct(product);

        if (!await _productRepository.CategoryExistsAsync(product.CategoryId))
        {
            throw new ArgumentException("Invalid CategoryId. Category does not exist.");
        }

        product.ProductId = 0;
        product.ProductName = product.ProductName.Trim();
        product.Category = null;
        product.OrderItems = new List<OrderItem>();

        return await _productRepository.CreateAsync(product);
    }

    public async Task<bool> UpdateAsync(int id, Product product)
    {
        if (id <= 0)
        {
            return false;
        }

        if (id != product.ProductId)
        {
            throw new ArgumentException("URL product ID and body product ID must match.");
        }

        ValidateProduct(product);

        var existingProduct = await _productRepository.GetByIdAsync(id);
        if (existingProduct is null)
        {
            return false;
        }

        if (!await _productRepository.CategoryExistsAsync(product.CategoryId))
        {
            throw new ArgumentException("Invalid CategoryId. Category does not exist.");
        }

        existingProduct.ProductName = product.ProductName.Trim();
        existingProduct.Description = product.Description;
        existingProduct.Price = product.Price;
        existingProduct.StockQuantity = product.StockQuantity;
        existingProduct.CategoryId = product.CategoryId;
        existingProduct.IsActive = product.IsActive;

        return await _productRepository.UpdateAsync(existingProduct);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        if (id <= 0 || !await _productRepository.ExistsAsync(id))
        {
            return false;
        }

        if (await _productRepository.HasOrderItemsAsync(id))
        {
            throw new InvalidOperationException(
                "Cannot delete this product because it is associated with existing orders.");
        }

        return await _productRepository.DeleteAsync(id);
    }

    private static void ValidateProduct(Product product)
    {
        if (string.IsNullOrWhiteSpace(product.ProductName))
        {
            throw new ArgumentException("Product name is required.");
        }

        if (product.ProductName.Length > 150)
        {
            throw new ArgumentException("Product name cannot exceed 150 characters.");
        }

        if (product.Description?.Length > 500)
        {
            throw new ArgumentException("Description cannot exceed 500 characters.");
        }

        if (product.Price <= 0)
        {
            throw new ArgumentException("Product price must be greater than zero.");
        }

        if (product.StockQuantity < 0)
        {
            throw new ArgumentException("Stock quantity cannot be negative.");
        }

        if (product.CategoryId <= 0)
        {
            throw new ArgumentException("CategoryId must be greater than zero.");
        }
    }
}
