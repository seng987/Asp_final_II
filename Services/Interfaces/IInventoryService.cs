using EcommerceAPI.Models;

namespace EcommerceAPI.Services.Interfaces
{
    public interface IInventoryService
    {
        Task<bool> IsStockAvailableAsync(int productId, int quantity);
        Task UpdateStockAsync(int productId, int quantityChange, string reason, int? userId = null);
        Task<int> GetProductStockAsync(int productId);
    }
}
