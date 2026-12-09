
using ECommerce.Api.DTOs.Cart;

namespace ECommerce.Api.Interfaces;

public interface ICartService
{
    Task<CartResponseDto> GetCartAsync(int userId);

    Task<CartResponseDto> AddToCartAsync(
        int userId,
        AddToCartRequestDto request);

    Task<CartResponseDto> UpdateCartItemAsync(
        int userId,
        int cartItemId,
        UpdateCartItemRequestDto request);

    Task<CartResponseDto> RemoveCartItemAsync(
        int userId,
        int cartItemId);
}
