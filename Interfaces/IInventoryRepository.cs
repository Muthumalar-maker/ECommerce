using ECommerce.Api.Models;

namespace ECommerce.Api.Interfaces;

public interface IInventoryRepository
{
    Task<List<Inventory>> GetAllAsync();

    Task<Inventory?> GetByProductIdAsync(int productId);

    Task<List<Inventory>> GetLowStockAsync();

    Task<List<Inventory>> GetOutOfStockAsync();

    Task<bool> UpdateStockAsync(int productId, int availableStock);
}