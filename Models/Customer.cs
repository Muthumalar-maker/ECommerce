
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Api.Models;

public class Customer
{
    public int CustomerId { get; set; }

    [Required]
    [MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [MaxLength(255)]
    public string Email { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? Phone { get; set; }

    [MaxLength(300)]
    public string? Address { get; set; }

    public DateTime RegisteredAt { get; set; }

    public bool IsActive { get; set; }

    public ICollection<Order> Orders { get; set; }
        = new List<Order>();
}
