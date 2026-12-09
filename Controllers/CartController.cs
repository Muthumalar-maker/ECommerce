
using System.Security.Claims;
using ECommerce.Api.DTOs.Cart;
using ECommerce.Api.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class CartController : ControllerBase
{
    private readonly ICartService _cartService;

    public CartController(ICartService cartService)
    {
        _cartService = cartService;
    }

    private int GetUserId()
    {
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!int.TryParse(userId, out int id))
        {
            throw new UnauthorizedAccessException(
                "Invalid user authentication.");
        }

        return id;
    }

    // GET: api/Cart
    [HttpGet]
    public async Task<IActionResult> GetCart()
    {
        try
        {
            var userId = GetUserId();

            var cart = await _cartService.GetCartAsync(userId);

            return Ok(cart);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }

    // POST: api/Cart/items
    [HttpPost("items")]
    public async Task<IActionResult> AddToCart(
        [FromBody] AddToCartRequestDto request)
    {
        try
        {
            var userId = GetUserId();

            var cart = await _cartService.AddToCartAsync(
                userId, request);

            return Ok(cart);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // PUT: api/Cart/items/{cartItemId}
    [HttpPut("items/{cartItemId:int}")]
    public async Task<IActionResult> UpdateCartItem(
        int cartItemId,
        [FromBody] UpdateCartItemRequestDto request)
    {
        try
        {
            var userId = GetUserId();

            var cart = await _cartService.UpdateCartItemAsync(
                userId, cartItemId, request);

            return Ok(cart);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // DELETE: api/Cart/items/{cartItemId}
    [HttpDelete("items/{cartItemId:int}")]
    public async Task<IActionResult> RemoveCartItem(
        int cartItemId)
    {
        try
        {
            var userId = GetUserId();

            var cart = await _cartService.RemoveCartItemAsync(
                userId, cartItemId);

            return Ok(cart);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
