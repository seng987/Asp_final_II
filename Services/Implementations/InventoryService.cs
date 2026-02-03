using EcommerceAPI.Data;
using EcommerceAPI.Models;
using EcommerceAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EcommerceAPI.Services.Implementations
{
    public class InventoryService : IInventoryService
    {
        private readonly EcommerceDbContext _context;

        public InventoryService(EcommerceDbContext context)
        {
            _context = context;
        }

        public async Task<bool> IsStockAvailableAsync(int productId, int quantity)
        {
            var product = await _context.Products.FindAsync(productId);
            return product != null && product.Stock >= quantity;
        }

        public async Task UpdateStockAsync(int productId, int quantityChange, string reason, int? userId = null)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product == null) throw new Exception("Product not found");

            product.Stock += quantityChange;

            var log = new InventoryLog
            {
                ProductID = productId,
                ChangeAmount = quantityChange,
                Reason = reason,
                UpdatedBy = userId
            };


            _context.InventoryLogs.Add(log);
            await _context.SaveChangesAsync();
        }

        public async Task<int> GetProductStockAsync(int productId)
        {
            var product = await _context.Products.FindAsync(productId);
            return product?.Stock ?? 0;
        }
    }
}
