using ECommerce.Api.Models;

namespace ECommerce.Api.Interfaces;

public interface ICartRepository
{
    Task<Cart?> GetCartByUserIdAsync(int userId);

    Task<Cart> CreateCartAsync(int userId);

    Task<CartItem?> GetCartItemAsync(int cartId, int productId);

    Task<CartItem?> GetCartItemByIdAsync(int cartId, int cartItemId);

    Task<CartItem> AddCartItemAsync(CartItem cartItem);

    Task<CartItem> UpdateCartItemAsync(CartItem cartItem);

    Task<bool> RemoveCartItemAsync(CartItem cartItem);

    Task SaveChangesAsync();
}