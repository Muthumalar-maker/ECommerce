
using ECommerce.Api.DTOs.Inventory;
using ECommerce.Api.Interfaces;
using ECommerce.Api.Models;

namespace ECommerce.Api.Services;

public class InventoryService : IInventoryService
{
    private readonly IInventoryRepository _inventoryRepository;
    private readonly ILogger<InventoryService> _logger;

    public InventoryService(
        IInventoryRepository inventoryRepository,
        ILogger<InventoryService> logger)
    {
        _inventoryRepository = inventoryRepository;
        _logger = logger;
    }

    // Get all inventory records
    public async Task<List<InventoryResponseDto>> GetAllAsync()
    {
        _logger.LogInformation("Fetching all inventory records.");

        var inventory = await _inventoryRepository.GetAllAsync();

        _logger.LogInformation(
            "Retrieved {InventoryCount} inventory records.",
            inventory.Count);

        return inventory.Select(MapToResponse).ToList();
    }

    // Get inventory by product ID
    public async Task<InventoryResponseDto?> GetByProductIdAsync(
        int productId)
    {
        _logger.LogInformation(
            "Fetching inventory for ProductId: {ProductId}",
            productId);

        if (productId <= 0)
        {
            _logger.LogWarning(
                "Invalid ProductId: {ProductId}",
                productId);

            return null;
        }

        var inventory =
            await _inventoryRepository.GetByProductIdAsync(productId);

        if (inventory == null)
        {
            _logger.LogWarning(
                "Inventory not found for ProductId: {ProductId}",
                productId);

            return null;
        }

        return MapToResponse(inventory);
    }

    // Get low-stock products
    public async Task<List<InventoryResponseDto>> GetLowStockAsync()
    {
        _logger.LogInformation(
            "Fetching products with low inventory.");

        var inventory = await _inventoryRepository.GetLowStockAsync();

        _logger.LogInformation(
            "Found {LowStockCount} low-stock products.",
            inventory.Count);

        return inventory.Select(MapToResponse).ToList();
    }

    // Get out-of-stock products
    public async Task<List<InventoryResponseDto>> GetOutOfStockAsync()
    {
        _logger.LogInformation(
            "Fetching out-of-stock products.");

        var inventory = await _inventoryRepository.GetOutOfStockAsync();

        _logger.LogWarning(
            "Found {OutOfStockCount} out-of-stock products.",
            inventory.Count);

        return inventory.Select(MapToResponse).ToList();
    }

    // Update inventory stock
    public async Task<bool> UpdateStockAsync(
        int productId,
        UpdateInventoryDto request)
    {
        _logger.LogInformation(
            "Updating inventory. ProductId: {ProductId}, NewStock: {NewStock}",
            productId,
            request.AvailableStock);

        if (productId <= 0)
            throw new ArgumentException(
                "ProductId must be greater than zero.");

        if (request.AvailableStock < 0)
            throw new ArgumentException(
                "Stock cannot be negative.");

        var existing =
            await _inventoryRepository.GetByProductIdAsync(productId);

        if (existing == null)
        {
            _logger.LogWarning(
                "Cannot update inventory. ProductId not found: {ProductId}",
                productId);

            return false;
        }

        var oldStock = existing.AvailableStock;

        var result = await _inventoryRepository.UpdateStockAsync(
            productId,
            request.AvailableStock);

        if (result)
        {
            _logger.LogInformation(
                "Inventory updated successfully. ProductId: {ProductId}, OldStock: {OldStock}, NewStock: {NewStock}",
                productId,
                oldStock,
                request.AvailableStock);
        }
        else
        {
            _logger.LogWarning(
                "Inventory update failed. ProductId: {ProductId}",
                productId);
        }

        return result;
    }

    // Map Inventory entity to response DTO
    private static InventoryResponseDto MapToResponse(
        Inventory inventory)
    {
        return new InventoryResponseDto
        {
            InventoryId = inventory.InventoryId,
            ProductId = inventory.ProductId,
            ProductName = inventory.Product?.ProductName ?? string.Empty,
            AvailableStock = inventory.AvailableStock,
            ReorderLevel = inventory.ReorderLevel,
            LastUpdated = inventory.LastUpdated,
            IsLowStock =
                inventory.AvailableStock <= inventory.ReorderLevel,
            IsOutOfStock = inventory.AvailableStock == 0
        };
    }
}
