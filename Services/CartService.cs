
using ECommerce.Api.DTOs.Cart;
using ECommerce.Api.Interfaces;
using ECommerce.Api.Models;

namespace ECommerce.Api.Services;

public class CartService : ICartService
{
    private readonly ICartRepository _cartRepository;
    private readonly IProductRepository _productRepository;

    public CartService(
        ICartRepository cartRepository,
        IProductRepository productRepository)
    {
        _cartRepository = cartRepository;
        _productRepository = productRepository;
    }

    public async Task<CartResponseDto> GetCartAsync(int userId)
    {
        var cart = await GetOrCreateCartAsync(userId);

        return MapCartToResponse(cart);
    }

    public async Task<CartResponseDto> AddToCartAsync(
        int userId,
        AddToCartRequestDto request)
    {
        if (request.Quantity < 1 || request.Quantity > 100)
        {
            throw new ArgumentException(
                "Quantity must be between 1 and 100.");
        }

        var product = await _productRepository
            .GetByIdAsync(request.ProductId);

        if (product == null || !product.IsActive)
        {
            throw new ArgumentException(
                "Product not found or unavailable.");
        }

        if (product.StockQuantity < 1)
        {
            throw new ArgumentException(
                "Product is out of stock.");
        }

        var cart = await GetOrCreateCartAsync(userId);

        var existingItem = await _cartRepository
            .GetCartItemAsync(cart.CartId, product.ProductId);

        int newQuantity = request.Quantity;

        if (existingItem != null)
        {
            newQuantity += existingItem.Quantity;

            if (newQuantity > product.StockQuantity)
            {
                throw new ArgumentException(
                    "Requested quantity exceeds available stock.");
            }

            existingItem.Quantity = newQuantity;

            await _cartRepository.UpdateCartItemAsync(existingItem);
        }
        else
        {
            if (newQuantity > product.StockQuantity)
            {
                throw new ArgumentException(
                    "Requested quantity exceeds available stock.");
            }

            var cartItem = new CartItem
            {
                CartId = cart.CartId,
                ProductId = product.ProductId,
                Quantity = newQuantity
            };

            await _cartRepository.AddCartItemAsync(cartItem);
        }

        cart.UpdatedAt = DateTime.UtcNow;

        await _cartRepository.SaveChangesAsync();

        return await GetCartAsync(userId);
    }

    public async Task<CartResponseDto> UpdateCartItemAsync(
        int userId,
        int cartItemId,
        UpdateCartItemRequestDto request)
    {
        if (request.Quantity < 1 || request.Quantity > 100)
        {
            throw new ArgumentException(
                "Quantity must be between 1 and 100.");
        }

        var cart = await GetOrCreateCartAsync(userId);

        var cartItem = await _cartRepository.GetCartItemByIdAsync(
            cart.CartId,
            cartItemId);

        if (cartItem == null)
        {
            throw new ArgumentException(
                "Cart item not found.");
        }

        if (request.Quantity > cartItem.Product.StockQuantity)
        {
            throw new ArgumentException(
                "Requested quantity exceeds available stock.");
        }

        if (!cartItem.Product.IsActive)
        {
            throw new ArgumentException(
                "Product is no longer available.");
        }

        cartItem.Quantity = request.Quantity;
        cart.UpdatedAt = DateTime.UtcNow;

        await _cartRepository.UpdateCartItemAsync(cartItem);
        await _cartRepository.SaveChangesAsync();

        return await GetCartAsync(userId);
    }

    public async Task<CartResponseDto> RemoveCartItemAsync(
        int userId,
        int cartItemId)
    {
        var cart = await GetOrCreateCartAsync(userId);

        var cartItem = await _cartRepository.GetCartItemByIdAsync(
            cart.CartId,
            cartItemId);

        if (cartItem == null)
        {
            throw new ArgumentException(
                "Cart item not found.");
        }

        await _cartRepository.RemoveCartItemAsync(cartItem);

        cart.UpdatedAt = DateTime.UtcNow;

        await _cartRepository.SaveChangesAsync();

        return await GetCartAsync(userId);
    }

    private async Task<Cart> GetOrCreateCartAsync(int userId)
    {
        var cart = await _cartRepository.GetCartByUserIdAsync(userId);

        if (cart == null)
        {
            cart = await _cartRepository.CreateCartAsync(userId);
        }

        return cart;
    }

    private static CartResponseDto MapCartToResponse(Cart cart)
    {
        var items = cart.CartItems.Select(item =>
            new CartItemResponseDto
            {
                CartItemId = item.CartItemId,
                ProductId = item.ProductId,
                ProductName = item.Product.ProductName,
                Price = item.Product.Price,
                Quantity = item.Quantity,
                Subtotal = item.Product.Price * item.Quantity,
                StockQuantity = item.Product.StockQuantity
            }).ToList();

        return new CartResponseDto
        {
            CartId = cart.CartId,
            Items = items,
            TotalItems = items.Sum(item => item.Quantity),
            TotalAmount = items.Sum(item => item.Subtotal)
        };
    }
}
