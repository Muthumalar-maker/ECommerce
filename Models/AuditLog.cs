
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Api.Models;

public class AuditLog
{
    public long AuditId { get; set; }

    [Required]
    [MaxLength(50)]
    public string EntityName { get; set; } = string.Empty;

    public int EntityId { get; set; }

    [Required]
    [MaxLength(20)]
    public string Action { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Details { get; set; }

    public DateTime CreatedAt { get; set; }
}
