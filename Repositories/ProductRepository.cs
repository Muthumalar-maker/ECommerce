
using ECommerce.Api.Data;
using ECommerce.Api.DTOs.Product;
using ECommerce.Api.Interfaces;
using ECommerce.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly ApplicationDbContext _context;

    public ProductRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Product>> GetAllAsync()
    {
        return await _context.Products
            .AsNoTracking()
            .Include(product => product.Category)
            .ToListAsync();
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _context.Products
            .Include(product => product.Category)
            .Include(product => product.Inventory)
            .FirstOrDefaultAsync(product => product.ProductId == id);
    }

    public async Task<Product> CreateAsync(Product product)
    {
        product.Inventory = new Inventory
        {
            AvailableStock = product.StockQuantity,
            ReorderLevel = 5,
            LastUpdated = DateTime.UtcNow
        };

        _context.Products.Add(product);

        await _context.SaveChangesAsync();

        return product;
    }

    public async Task<bool> UpdateAsync(Product product)
    {
        if (product.Inventory == null)
        {
            product.Inventory = new Inventory
            {
                ProductId = product.ProductId,
                AvailableStock = product.StockQuantity,
                ReorderLevel = 5,
                LastUpdated = DateTime.UtcNow
            };
        }
        else
        {
            product.Inventory.AvailableStock = product.StockQuantity;
            product.Inventory.LastUpdated = DateTime.UtcNow;
        }

        _context.Products.Update(product);

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var product = await _context.Products
            .Include(item => item.Inventory)
            .FirstOrDefaultAsync(item => item.ProductId == id);

        if (product is null)
        {
            return false;
        }

        if (product.Inventory != null)
        {
            _context.Inventories.Remove(product.Inventory);
        }

        _context.Products.Remove(product);

        await _context.SaveChangesAsync();

        return true;
    }

    public Task<bool> ExistsAsync(int id)
    {
        return _context.Products
            .AnyAsync(product => product.ProductId == id);
    }

    public Task<bool> CategoryExistsAsync(int categoryId)
    {
        return _context.Categories
            .AnyAsync(category => category.CategoryId == categoryId);
    }

    public Task<bool> HasOrderItemsAsync(int productId)
    {
        return _context.OrderItems
            .AnyAsync(item => item.ProductId == productId);
    }

    public async Task<ProductPagedResponseDto> SearchAsync(
        ProductSearchRequestDto request)
    {
        var query = _context.Products
            .AsNoTracking()
            .Include(product => product.Category)
            .Where(product => product.IsActive)
            .AsQueryable();

        // Keyword search
        if (!string.IsNullOrWhiteSpace(request.Keyword))
        {
            var keyword = request.Keyword.Trim();

            query = query.Where(product =>
                product.ProductName.Contains(keyword) ||
                (product.Description != null &&
                 product.Description.Contains(keyword)));
        }

        // Category filter
        if (request.CategoryId.HasValue)
        {
            query = query.Where(product =>
                product.CategoryId == request.CategoryId.Value);
        }

        // Minimum price filter
        if (request.MinPrice.HasValue)
        {
            query = query.Where(product =>
                product.Price >= request.MinPrice.Value);
        }

        // Maximum price filter
        if (request.MaxPrice.HasValue)
        {
            query = query.Where(product =>
                product.Price <= request.MaxPrice.Value);
        }

        var totalCount = await query.CountAsync();

        // Sorting
        query = request.SortBy.ToLower() switch
        {
            "price" => request.SortOrder.ToLower() == "desc"
                ? query.OrderByDescending(product => product.Price)
                : query.OrderBy(product => product.Price),

            "name" => request.SortOrder.ToLower() == "desc"
                ? query.OrderByDescending(product => product.ProductName)
                : query.OrderBy(product => product.ProductName),

            _ => query.OrderBy(product => product.ProductName)
        };

        // Pagination
        var products = await query
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync();

        var totalPages = (int)Math.Ceiling(
            totalCount / (double)request.PageSize);

        return new ProductPagedResponseDto
        {
            Products = products.Select(product => new ProductResponseDto
            {
                ProductId = product.ProductId,
                ProductName = product.ProductName,
                Description = product.Description,
                Price = product.Price,
                StockQuantity = product.StockQuantity,
                CategoryId = product.CategoryId,
                CategoryName = product.Category?.CategoryName,
                IsActive = product.IsActive
            }).ToList(),

            TotalCount = totalCount,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            TotalPages = totalPages
        };
    }
}
