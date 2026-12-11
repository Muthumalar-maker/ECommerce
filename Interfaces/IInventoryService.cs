using ECommerce.Api.DTOs.Inventory;

namespace ECommerce.Api.Interfaces;

public interface IInventoryService
{
    Task<List<InventoryResponseDto>> GetAllAsync();

    Task<InventoryResponseDto?> GetByProductIdAsync(int productId);

    Task<List<InventoryResponseDto>> GetLowStockAsync();

    Task<List<InventoryResponseDto>> GetOutOfStockAsync();

    Task<bool> UpdateStockAsync(
        int productId,
        UpdateInventoryDto request);
}