using Microsoft.AspNetCore.Mvc;
using EcommerceAPI.Services.Interfaces;
using EcommerceAPI.DTOs;
using EcommerceAPI.Models;

namespace EcommerceAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WishlistController : ControllerBase
    {
        private readonly IWishlistService _wishlistService;

        public WishlistController(IWishlistService wishlistService)
        {
            _wishlistService = wishlistService;
        }

        // GET: api/Wishlist/user/5
        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetUserWishlist(int userId)
        {
            var products = await _wishlistService.GetUserWishlistAsync(userId);
            var productDtos = products.Select(p => new ProductDto
            {
                ProductID = p.ProductID,
                CategoryID = p.CategoryID,
                CategoryName = p.Category?.CategoryName ?? "Unknown",
                ProductName = p.ProductName,
                Price = p.Price,
                Stock = p.Stock,
                ImageURL = p.ImageURL
            });

            return Ok(productDtos);
        }

        // POST: api/Wishlist/user/5/product/10
        [HttpPost("user/{userId}/product/{productId}")]
        public async Task<IActionResult> AddToWishlist(int userId, int productId)
        {
            var result = await _wishlistService.AddToWishlistAsync(userId, productId);
            if (!result) return BadRequest("Product already in wishlist or user/product not found");

            return Ok("Product added to wishlist");
        }

        // DELETE: api/Wishlist/user/5/product/10
        [HttpDelete("user/{userId}/product/{productId}")]
        public async Task<IActionResult> RemoveFromWishlist(int userId, int productId)
        {
            var result = await _wishlistService.RemoveFromWishlistAsync(userId, productId);
            if (!result) return NotFound("Product not found in wishlist");

            return Ok("Product removed from wishlist");
        }
    }
}
