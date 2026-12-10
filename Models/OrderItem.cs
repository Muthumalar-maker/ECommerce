
using System.ComponentModel.DataAnnotations.Schema;

namespace ECommerce.Api.Models;

public class OrderItem
{
    public int OrderItemId { get; set; }

    public int OrderId { get; set; }

    public int ProductId { get; set; }

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal UnitPrice { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
    [Column(TypeName = "decimal(12,2)")]
    public decimal? Subtotal { get; private set; }

    public Order? Order { get; set; }

    public Product? Product { get; set; }
}
