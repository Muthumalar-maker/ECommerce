using ECommerce.Api.DTOs.Order;

namespace ECommerce.Api.Interfaces;

public interface ICheckoutService
{
    Task<CheckoutResponseDto> CheckoutAsync(
        int userId,
        CheckoutRequestDto request);
}