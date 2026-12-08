using System.ComponentModel.DataAnnotations;

namespace ECommerce.Api.DTOs;

public class CreateCategoryDto
{
    [Required]
    public string CategoryName { get; set; } = string.Empty;

    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;
}