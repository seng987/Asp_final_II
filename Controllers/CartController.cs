using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EcommerceAPI.Data;
using EcommerceAPI.Models;
using EcommerceAPI.DTOs;

namespace EcommerceAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly EcommerceDbContext _context;

        public CartController(EcommerceDbContext context)
        {
            _context = context;
        }

        // GET: api/Cart/user/5
        [HttpGet("user/{userId}")]
        public async Task<ActionResult<CartDto>> GetUserCart(int userId)
        {
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Product)
                .FirstOrDefaultAsync(c => c.UserID == userId);

            if (cart == null)
            {
                // Create a new cart for the user if doesn't exist
                cart = new Cart
                {
                    UserID = userId,
                    CreatedAt = DateTime.UtcNow
                };
                _context.Carts.Add(cart);
                await _context.SaveChangesAsync();
            }

            var cartDto = new CartDto
            {
                CartID = cart.CartID,
                UserID = cart.UserID,
                CreatedAt = cart.CreatedAt,
                CartItems = cart.CartItems.Select(ci => new CartItemDto
                {
                    CartItemID = ci.CartItemID,
                    ProductID = ci.ProductID,
                    ProductName = ci.Product.ProductName,
                    Price = ci.Product.Price,
                    Quantity = ci.Quantity,
                    Total = ci.Product.Price * ci.Quantity
                }).ToList()
            };

            return Ok(cartDto);
        }

        // POST: api/Cart/user/5/add
        [HttpPost("user/{userId}/add")]
        public async Task<ActionResult<CartDto>> AddToCart(int userId, AddToCartDto addToCartDto)
        {
            // Check if product exists
            var product = await _context.Products.FindAsync(addToCartDto.ProductID);
            if (product == null)
            {
                return NotFound("Product not found");
            }

            // Check if product has enough stock
            if (product.Stock < addToCartDto.Quantity)
            {
                return BadRequest("Insufficient stock");
            }

            // Get or create cart
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.UserID == userId);

            if (cart == null)
            {
                cart = new Cart
                {
                    UserID = userId,
                    CreatedAt = DateTime.UtcNow
                };
                _context.Carts.Add(cart);
                await _context.SaveChangesAsync();
            }

            // Check if item already exists in cart
            var existingCartItem = cart.CartItems
                .FirstOrDefault(ci => ci.ProductID == addToCartDto.ProductID);

            if (existingCartItem != null)
            {
                // Update quantity
                existingCartItem.Quantity += addToCartDto.Quantity;
            }
            else
            {
                // Add new item
                var cartItem = new CartItem
                {
                    CartID = cart.CartID,
                    ProductID = addToCartDto.ProductID,
                    Quantity = addToCartDto.Quantity
                };
                _context.CartItems.Add(cartItem);
            }

            await _context.SaveChangesAsync();

            return await GetUserCart(userId);
        }

        // PUT: api/Cart/items/5
        [HttpPut("items/{cartItemId}")]
        public async Task<IActionResult> UpdateCartItem(int cartItemId, UpdateCartItemDto updateDto)
        {
            var cartItem = await _context.CartItems
                .Include(ci => ci.Product)
                .FirstOrDefaultAsync(ci => ci.CartItemID == cartItemId);

            if (cartItem == null)
            {
                return NotFound();
            }

            // Check if product has enough stock
            if (cartItem.Product.Stock < updateDto.Quantity)
            {
                return BadRequest("Insufficient stock");
            }

            cartItem.Quantity = updateDto.Quantity;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Cart/items/5
        [HttpDelete("items/{cartItemId}")]
        public async Task<IActionResult> RemoveCartItem(int cartItemId)
        {
            var cartItem = await _context.CartItems.FindAsync(cartItemId);
            if (cartItem == null)
            {
                return NotFound();
            }

            _context.CartItems.Remove(cartItem);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Cart/user/5/clear
        [HttpDelete("user/{userId}/clear")]
        public async Task<IActionResult> ClearCart(int userId)
        {
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.UserID == userId);

            if (cart == null)
            {
                return NotFound();
            }

            _context.CartItems.RemoveRange(cart.CartItems);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
