using ECommerce.Api.DTOs.Inventory;
using ECommerce.Api.Interfaces;
using ECommerce.Api.Models;

namespace ECommerce.Api.Services;

public class InventoryService : IInventoryService
{
    private readonly IInventoryRepository _inventoryRepository;

    public InventoryService(IInventoryRepository inventoryRepository)
    {
        _inventoryRepository = inventoryRepository;
    }

    public async Task<List<InventoryResponseDto>> GetAllAsync()
    {
        var inventory = await _inventoryRepository.GetAllAsync();

        return inventory.Select(MapToResponse).ToList();
    }

    public async Task<InventoryResponseDto?> GetByProductIdAsync(
        int productId)
    {
        if (productId <= 0)
            return null;

        var inventory =
            await _inventoryRepository.GetByProductIdAsync(productId);

        return inventory == null ? null : MapToResponse(inventory);
    }

    public async Task<List<InventoryResponseDto>> GetLowStockAsync()
    {
        var inventory = await _inventoryRepository.GetLowStockAsync();

        return inventory.Select(MapToResponse).ToList();
    }

    public async Task<List<InventoryResponseDto>> GetOutOfStockAsync()
    {
        var inventory = await _inventoryRepository.GetOutOfStockAsync();

        return inventory.Select(MapToResponse).ToList();
    }

    public async Task<bool> UpdateStockAsync(
        int productId,
        UpdateInventoryDto request)
    {
        if (productId <= 0)
            throw new ArgumentException("ProductId must be greater than zero.");

        if (request.AvailableStock < 0)
            throw new ArgumentException("Stock cannot be negative.");

        var existing =
            await _inventoryRepository.GetByProductIdAsync(productId);

        if (existing == null)
            return false;

        return await _inventoryRepository.UpdateStockAsync(
            productId,
            request.AvailableStock);
    }

    private static InventoryResponseDto MapToResponse(Inventory inventory)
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