using System.ComponentModel.DataAnnotations;

namespace ECommerce.Api.DTOs.Inventory;

public class UpdateInventoryDto
{
    [Range(0, int.MaxValue,
        ErrorMessage = "Available stock cannot be negative.")]
    public int AvailableStock { get; set; }
}