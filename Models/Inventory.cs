
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Api.Models;

public class Inventory
{
    public int InventoryId { get; set; }

    public int ProductId { get; set; }

    [Range(0, int.MaxValue)]
    public int AvailableStock { get; set; }

    [Range(0, int.MaxValue)]
    public int ReorderLevel { get; set; } = 5;

    public DateTime LastUpdated { get; set; } = DateTime.UtcNow;

    // Navigation property
    public Product? Product { get; set; }
}
