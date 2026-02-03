using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EcommerceAPI.Data;
using EcommerceAPI.Models;
using EcommerceAPI.DTOs;
using EcommerceAPI.Services.Interfaces;

namespace EcommerceAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        // GET: api/Cart/user/5
        [HttpGet("user/{userId}")]
        public async Task<ActionResult<CartDto>> GetUserCart(int userId)
        {
            var cart = await _cartService.GetCartByUserIdAsync(userId);
            return Ok(cart);
        }

        // POST: api/Cart/user/5/add
        [HttpPost("user/{userId}/add")]
        public async Task<ActionResult<CartDto>> AddToCart(int userId, AddToCartDto addToCartDto)
        {
            try
            {
                var cart = await _cartService.AddToCartAsync(userId, addToCartDto);
                return Ok(cart);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // PUT: api/Cart/items/5
        [HttpPut("items/{cartItemId}")]
        public async Task<IActionResult> UpdateCartItem(int cartItemId, [FromQuery] int userId, UpdateCartItemDto updateDto)
        {
            // Note: Added userId to query or would need it from context in a real app for security
            var result = await _cartService.UpdateCartItemAsync(userId, cartItemId, updateDto.Quantity);
            if (!result) return NotFound();

            return NoContent();
        }

        // DELETE: api/Cart/items/5
        [HttpDelete("items/{cartItemId}")]
        public async Task<IActionResult> RemoveCartItem(int cartItemId, [FromQuery] int userId)
        {
            var result = await _cartService.RemoveFromCartAsync(userId, cartItemId);
            if (!result) return NotFound();

            return NoContent();
        }

        // DELETE: api/Cart/user/5/clear
        [HttpDelete("user/{userId}/clear")]
        public async Task<IActionResult> ClearCart(int userId)
        {
            var result = await _cartService.ClearCartAsync(userId);
            if (!result) return NotFound();

            return NoContent();
        }
    }
}

