using EcommerceAPI.Data;
using EcommerceAPI.Models;
using EcommerceAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EcommerceAPI.Services.Implementations
{
    public class WishlistService : IWishlistService
    {
        private readonly EcommerceDbContext _context;

        public WishlistService(EcommerceDbContext context)
        {
            _context = context;
        }

        public async Task<bool> AddToWishlistAsync(int userId, int productId)
        {
            if (await _context.Wishlists.AnyAsync(w => w.UserID == userId && w.ProductID == productId))
                return false;

            var wishlist = new Wishlist
            {
                UserID = userId,
                ProductID = productId
            };

            _context.Wishlists.Add(wishlist);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RemoveFromWishlistAsync(int userId, int productId)
        {
            var wishlist = await _context.Wishlists.FirstOrDefaultAsync(w => w.UserID == userId && w.ProductID == productId);
            if (wishlist == null) return false;

            _context.Wishlists.Remove(wishlist);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Product>> GetUserWishlistAsync(int userId)
        {
            return await _context.Wishlists
                .Where(w => w.UserID == userId)
                .Include(w => w.Product)
                .Select(w => w.Product)
                .ToListAsync();
        }
    }
}
