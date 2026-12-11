using ECommerce.Api.Data;
using ECommerce.Api.Interfaces;
using ECommerce.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.Repositories;

public class InventoryRepository : IInventoryRepository
{
    private readonly ApplicationDbContext _context;

    public InventoryRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Inventory>> GetAllAsync()
    {
        return await _context.Inventories
            .Include(i => i.Product)
            .AsNoTracking()
            .OrderBy(i => i.ProductId)
            .ToListAsync();
    }

    public async Task<Inventory?> GetByProductIdAsync(int productId)
    {
        return await _context.Inventories
            .Include(i => i.Product)
            .FirstOrDefaultAsync(i => i.ProductId == productId);
    }

    public async Task<List<Inventory>> GetLowStockAsync()
    {
        return await _context.Inventories
            .Include(i => i.Product)
            .AsNoTracking()
            .Where(i => i.AvailableStock <= i.ReorderLevel)
            .OrderBy(i => i.AvailableStock)
            .ToListAsync();
    }

    public async Task<List<Inventory>> GetOutOfStockAsync()
    {
        return await _context.Inventories
            .Include(i => i.Product)
            .AsNoTracking()
            .Where(i => i.AvailableStock == 0)
            .ToListAsync();
    }

    public async Task<bool> UpdateStockAsync(
        int productId,
        int availableStock)
    {
        var inventory = await _context.Inventories
            .Include(i => i.Product)
            .FirstOrDefaultAsync(i => i.ProductId == productId);

        if (inventory == null || inventory.Product == null)
            return false;

        inventory.AvailableStock = availableStock;
        inventory.Product.StockQuantity = availableStock;
        inventory.LastUpdated = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return true;
    }
}