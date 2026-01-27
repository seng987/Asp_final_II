using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EcommerceAPI.Data;
using EcommerceAPI.Models;
using EcommerceAPI.DTOs;

namespace EcommerceAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly EcommerceDbContext _context;

        public OrdersController(EcommerceDbContext context)
        {
            _context = context;
        }

        // GET: api/Orders/user/5
        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<OrderDto>>> GetUserOrders(int userId)
        {
            var orders = await _context.Orders
                .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Product)
                .Include(o => o.Payment)
                .Where(o => o.UserID == userId)
                .Select(o => new OrderDto
                {
                    OrderID = o.OrderID,
                    UserID = o.UserID,
                    OrderDate = o.OrderDate,
                    SubTotal = o.SubTotal,
                    DiscountAll = o.DiscountAll,
                    GrandTotal = o.GrandTotal,
                    OrderDetails = o.OrderDetails.Select(od => new OrderDetailDto
                    {
                        OrderDetailID = od.OrderDetailID,
                        ProductID = od.ProductID,
                        ProductName = od.Product.ProductName,
                        Quantity = od.Quantity,
                        UnitPrice = od.UnitPrice,
                        DiscountByItem = od.DiscountByItem,
                        LineTotal = od.LineTotal
                    }).ToList(),
                    Payment = o.Payment != null ? new PaymentDto
                    {
                        PaymentID = o.Payment.PaymentID,
                        OrderID = o.Payment.OrderID,
                        PaymentType = o.Payment.PaymentType,
                        PaymentStatus = o.Payment.PaymentStatus
                    } : null
                })
                .ToListAsync();

            return Ok(orders);
        }

        // GET: api/Orders/5
        [HttpGet("{id}")]
        public async Task<ActionResult<OrderDto>> GetOrder(int id)
        {
            var order = await _context.Orders
                .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Product)
                .Include(o => o.Payment)
                .FirstOrDefaultAsync(o => o.OrderID == id);

            if (order == null)
            {
                return NotFound();
            }

            var orderDto = new OrderDto
            {
                OrderID = order.OrderID,
                UserID = order.UserID,
                OrderDate = order.OrderDate,
                SubTotal = order.SubTotal,
                DiscountAll = order.DiscountAll,
                GrandTotal = order.GrandTotal,
                OrderDetails = order.OrderDetails.Select(od => new OrderDetailDto
                {
                    OrderDetailID = od.OrderDetailID,
                    ProductID = od.ProductID,
                    ProductName = od.Product.ProductName,
                    Quantity = od.Quantity,
                    UnitPrice = od.UnitPrice,
                    DiscountByItem = od.DiscountByItem,
                    LineTotal = od.LineTotal
                }).ToList(),
                Payment = order.Payment != null ? new PaymentDto
                {
                    PaymentID = order.Payment.PaymentID,
                    OrderID = order.Payment.OrderID,
                    PaymentType = order.Payment.PaymentType,
                    PaymentStatus = order.Payment.PaymentStatus
                } : null
            };

            return Ok(orderDto);
        }

        // POST: api/Orders/user/5
        [HttpPost("user/{userId}")]
        public async Task<ActionResult<OrderDto>> CreateOrder(int userId, CreateOrderDto createDto)
        {
            if (createDto.OrderDetails == null || !createDto.OrderDetails.Any())
            {
                return BadRequest("Order must have at least one item");
            }

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                decimal subtotal = 0;
                var orderDetails = new List<OrderDetail>();

                // Validate and prepare order details
                foreach (var item in createDto.OrderDetails)
                {
                    var product = await _context.Products.FindAsync(item.ProductID);
                    if (product == null)
                    {
                        return BadRequest($"Product with ID {item.ProductID} not found");
                    }

                    if (product.Stock < item.Quantity)
                    {
                        return BadRequest($"Insufficient stock for product {product.ProductName}");
                    }

                    var lineTotal = (product.Price * item.Quantity) - item.DiscountByItem;
                    subtotal += lineTotal;

                    orderDetails.Add(new OrderDetail
                    {
                        ProductID = item.ProductID,
                        Quantity = item.Quantity,
                        UnitPrice = product.Price,
                        DiscountByItem = item.DiscountByItem,
                        LineTotal = lineTotal
                    });

                    // Update product stock
                    product.Stock -= item.Quantity;
                }

                // Create order
                var grandTotal = subtotal - createDto.DiscountAll;
                var order = new Order
                {
                    UserID = userId,
                    OrderDate = DateTime.UtcNow,
                    SubTotal = subtotal,
                    DiscountAll = createDto.DiscountAll,
                    GrandTotal = grandTotal
                };

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();

                // Add order details
                foreach (var detail in orderDetails)
                {
                    detail.OrderID = order.OrderID;
                }
                _context.OrderDetails.AddRange(orderDetails);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return await GetOrder(order.OrderID);
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // GET: api/Orders
        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderDto>>> GetAllOrders()
        {
            var orders = await _context.Orders
                .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Product)
                .Include(o => o.Payment)
                .Select(o => new OrderDto
                {
                    OrderID = o.OrderID,
                    UserID = o.UserID,
                    OrderDate = o.OrderDate,
                    SubTotal = o.SubTotal,
                    DiscountAll = o.DiscountAll,
                    GrandTotal = o.GrandTotal,
                    OrderDetails = o.OrderDetails.Select(od => new OrderDetailDto
                    {
                        OrderDetailID = od.OrderDetailID,
                        ProductID = od.ProductID,
                        ProductName = od.Product.ProductName,
                        Quantity = od.Quantity,
                        UnitPrice = od.UnitPrice,
                        DiscountByItem = od.DiscountByItem,
                        LineTotal = od.LineTotal
                    }).ToList(),
                    Payment = o.Payment != null ? new PaymentDto
                    {
                        PaymentID = o.Payment.PaymentID,
                        OrderID = o.Payment.OrderID,
                        PaymentType = o.Payment.PaymentType,
                        PaymentStatus = o.Payment.PaymentStatus
                    } : null
                })
                .ToListAsync();

            return Ok(orders);
        }

        // DELETE: api/Orders/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return NotFound();
            }

            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
