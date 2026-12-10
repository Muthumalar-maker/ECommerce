using System.ComponentModel.DataAnnotations;

namespace ECommerce.Api.DTOs.Order;

public class CheckoutRequestDto
{
    [Required]
    [MaxLength(30)]
    public string PaymentMethod { get; set; } = string.Empty;
}