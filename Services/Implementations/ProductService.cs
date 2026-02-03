using EcommerceAPI.Data;
using EcommerceAPI.Models;
using EcommerceAPI.DTOs;
using EcommerceAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EcommerceAPI.Services.Implementations
{
    public class ProductService : IProductService
    {
        private readonly EcommerceDbContext _context;

        public ProductService(EcommerceDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ProductDto>> GetAllProductsAsync()
        {
            return await _context.Products
                .Include(p => p.Category)
                .Select(p => MapToDto(p))
                .ToListAsync();
        }

        public async Task<ProductDto?> GetProductByIdAsync(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.ProductID == id);

            return product != null ? MapToDto(product) : null;
        }

        public async Task<IEnumerable<ProductDto>> GetProductsByCategoryAsync(int categoryId)
        {
            return await _context.Products
                .Include(p => p.Category)
                .Where(p => p.CategoryID == categoryId)
                .Select(p => MapToDto(p))
                .ToListAsync();
        }

        public async Task<ProductDto> CreateProductAsync(CreateProductDto dto)
        {
            var product = new Product
            {
                CategoryID = dto.CategoryID,
                ProductName = dto.ProductName,
                Price = dto.Price,
                Stock = dto.Stock,
                ImageURL = dto.ImageURL
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            // Re-fetch to get category name
            return await GetProductByIdAsync(product.ProductID) ?? throw new Exception("Failed to create product");
        }

        public async Task<bool> UpdateProductAsync(int id, UpdateProductDto dto)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return false;

            product.CategoryID = dto.CategoryID;
            product.ProductName = dto.ProductName;
            product.Price = dto.Price;
            product.Stock = dto.Stock;
            product.ImageURL = dto.ImageURL;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return false;

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return true;
        }

        private static ProductDto MapToDto(Product p)
        {
            return new ProductDto
            {
                ProductID = p.ProductID,
                CategoryID = p.CategoryID,
                CategoryName = p.Category?.CategoryName ?? "Unknown",
                ProductName = p.ProductName,
                Price = p.Price,
                Stock = p.Stock,
                ImageURL = p.ImageURL
            };
        }
    }
}
