using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EcommerceAPI.Data;
using EcommerceAPI.Models;
using EcommerceAPI.DTOs;

namespace EcommerceAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly EcommerceDbContext _context;

        public ProductsController(EcommerceDbContext context)
        {
            _context = context;
        }

        // GET: api/Products
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetProducts()
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .Select(p => new ProductDto
                {
                    ProductID = p.ProductID,
                    CategoryID = p.CategoryID,
                    CategoryName = p.Category.CategoryName,
                    ProductName = p.ProductName,
                    Price = p.Price,
                    Stock = p.Stock,
                    ImageFile = p.ImageFile
                })
                .ToListAsync();

            return Ok(products);
        }

        // GET: api/Products/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDto>> GetProduct(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.ProductID == id);

            if (product == null)
            {
                return NotFound();
            }

            var productDto = new ProductDto
            {
                ProductID = product.ProductID,
                CategoryID = product.CategoryID,
                CategoryName = product.Category.CategoryName,
                ProductName = product.ProductName,
                Price = product.Price,
                Stock = product.Stock,
                ImageFile = product.ImageFile
            };

            return Ok(productDto);
        }

        // GET: api/Products/category/5
        [HttpGet("category/{categoryId}")]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetProductsByCategory(int categoryId)
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .Where(p => p.CategoryID == categoryId)
                .Select(p => new ProductDto
                {
                    ProductID = p.ProductID,
                    CategoryID = p.CategoryID,
                    CategoryName = p.Category.CategoryName,
                    ProductName = p.ProductName,
                    Price = p.Price,
                    Stock = p.Stock,
                    ImageFile = p.ImageFile
                })
                .ToListAsync();

            return Ok(products);
        }

        // POST: api/Products
        [HttpPost]
        public async Task<ActionResult<ProductDto>> CreateProduct(CreateProductDto createDto)
        {
            // Check if category exists
            if (!await _context.Categories.AnyAsync(c => c.CategoryID == createDto.CategoryID))
            {
                return BadRequest("Category does not exist");
            }

            var product = new Product
            {
                CategoryID = createDto.CategoryID,
                ProductName = createDto.ProductName,
                Price = createDto.Price,
                Stock = createDto.Stock,
                ImageFile = createDto.ImageFile
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            var category = await _context.Categories.FindAsync(product.CategoryID);

            var productDto = new ProductDto
            {
                ProductID = product.ProductID,
                CategoryID = product.CategoryID,
                CategoryName = category!.CategoryName,
                ProductName = product.ProductName,
                Price = product.Price,
                Stock = product.Stock,
                ImageFile = product.ImageFile
            };

            return CreatedAtAction(nameof(GetProduct), new { id = product.ProductID }, productDto);
        }

        // PUT: api/Products/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id, UpdateProductDto updateDto)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
            {
                return NotFound();
            }

            // Check if category exists
            if (!await _context.Categories.AnyAsync(c => c.CategoryID == updateDto.CategoryID))
            {
                return BadRequest("Category does not exist");
            }

            product.CategoryID = updateDto.CategoryID;
            product.ProductName = updateDto.ProductName;
            product.Price = updateDto.Price;
            product.Stock = updateDto.Stock;
            product.ImageFile = updateDto.ImageFile;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProductExists(id))
                {
                    return NotFound();
                }
                throw;
            }

            return NoContent();
        }

        // DELETE: api/Products/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ProductExists(int id)
        {
            return _context.Products.Any(e => e.ProductID == id);
        }
    }
}
