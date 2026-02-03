using EcommerceAPI.Data;
using EcommerceAPI.Models;
using EcommerceAPI.DTOs;
using EcommerceAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EcommerceAPI.Services.Implementations
{
    public class CartService : ICartService
    {
        private readonly EcommerceDbContext _context;
        private readonly IInventoryService _inventoryService;

        public CartService(EcommerceDbContext context, IInventoryService inventoryService)
        {
            _context = context;
            _inventoryService = inventoryService;
        }

        public async Task<CartDto> GetCartByUserIdAsync(int userId)
        {
            var cart = await GetOrCreateCartAsync(userId);
            return MapToDto(cart);
        }

        public async Task<CartDto> AddToCartAsync(int userId, AddToCartDto dto)
        {
            if (!await _inventoryService.IsStockAvailableAsync(dto.ProductID, dto.Quantity))
                throw new Exception("Insufficient stock");

            var cart = await GetOrCreateCartAsync(userId);
            var existingItem = cart.CartItems.FirstOrDefault(ci => ci.ProductID == dto.ProductID);

            if (existingItem != null)
            {
                existingItem.Quantity += dto.Quantity;
            }
            else
            {
                cart.CartItems.Add(new CartItem { ProductID = dto.ProductID, Quantity = dto.Quantity });
            }

            await _context.SaveChangesAsync();
            return MapToDto(cart);
        }

        public async Task<bool> UpdateCartItemAsync(int userId, int cartItemId, int quantity)
        {
            var cartItem = await _context.CartItems
                .Include(ci => ci.Cart)
                .Include(ci => ci.Product)
                .FirstOrDefaultAsync(ci => ci.CartItemID == cartItemId && ci.Cart.UserID == userId);

            if (cartItem == null) return false;

            if (quantity > cartItem.Product.Stock)
                throw new Exception("Insufficient stock");

            cartItem.Quantity = quantity;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RemoveFromCartAsync(int userId, int cartItemId)
        {
            var cartItem = await _context.CartItems
                .Include(ci => ci.Cart)
                .FirstOrDefaultAsync(ci => ci.CartItemID == cartItemId && ci.Cart.UserID == userId);

            if (cartItem == null) return false;

            _context.CartItems.Remove(cartItem);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ClearCartAsync(int userId)
        {
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.UserID == userId);

            if (cart == null) return false;

            _context.CartItems.RemoveRange(cart.CartItems);
            await _context.SaveChangesAsync();
            return true;
        }

        private async Task<Cart> GetOrCreateCartAsync(int userId)
        {
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Product)
                .FirstOrDefaultAsync(c => c.UserID == userId);

            if (cart == null)
            {
                cart = new Cart { UserID = userId };
                _context.Carts.Add(cart);
                await _context.SaveChangesAsync();
            }

            return cart;
        }

        private static CartDto MapToDto(Cart c)
        {
            return new CartDto
            {
                CartID = c.CartID,
                UserID = c.UserID,
                CreatedAt = c.CreatedAt,
                CartItems = c.CartItems.Select(ci => new CartItemDto
                {
                    CartItemID = ci.CartItemID,
                    ProductID = ci.ProductID,
                    ProductName = ci.Product?.ProductName ?? "Unknown",
                    Price = ci.Product?.Price ?? 0,
                    Quantity = ci.Quantity,
                    Total = (ci.Product?.Price ?? 0) * ci.Quantity
                }).ToList()
            };
        }
    }
}
