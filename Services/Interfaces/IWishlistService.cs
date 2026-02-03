using EcommerceAPI.Models;

namespace EcommerceAPI.Services.Interfaces
{
    public interface IWishlistService
    {
        Task<bool> AddToWishlistAsync(int userId, int productId);
        Task<bool> RemoveFromWishlistAsync(int userId, int productId);
        Task<IEnumerable<Product>> GetUserWishlistAsync(int userId);
    }
}
