using EcommerceAPI.Data;
using EcommerceAPI.Models;
using EcommerceAPI.DTOs;
using EcommerceAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EcommerceAPI.Services.Implementations
{
    public class OrderService : IOrderService
    {
        private readonly EcommerceDbContext _context;
        private readonly IInventoryService _inventoryService;
        private readonly ICouponService _couponService;

        public OrderService(EcommerceDbContext context, IInventoryService inventoryService, ICouponService couponService)
        {
            _context = context;
            _inventoryService = inventoryService;
            _couponService = couponService;
        }

        public async Task<Order> CreateOrderAsync(int userId, CreateOrderDto dto, string? couponCode = null)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                decimal subtotal = 0;
                var orderDetails = new List<OrderDetail>();

                foreach (var item in dto.OrderDetails)
                {
                    var product = await _context.Products.FindAsync(item.ProductID);
                    if (product == null) throw new Exception($"Product {item.ProductID} not found");

                    if (!await _inventoryService.IsStockAvailableAsync(item.ProductID, item.Quantity))
                        throw new Exception($"Insufficient stock for product {product.ProductName}");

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

                    await _inventoryService.UpdateStockAsync(item.ProductID, -item.Quantity, $"Order Creation", userId);
                }

                decimal discountAll = dto.DiscountAll;
                Coupon? appliedCoupon = null;

                if (!string.IsNullOrEmpty(couponCode))
                {
                    var (isValid, message, coupon) = await _couponService.ValidateCouponAsync(couponCode, subtotal);
                    if (!isValid) throw new Exception(message);
                    
                    appliedCoupon = coupon;
                    // For simplicity, adding coupon discount to discountAll
                    discountAll += appliedCoupon!.DiscountType == "Percentage" 
                        ? (subtotal * appliedCoupon.DiscountValue / 100) 
                        : appliedCoupon.DiscountValue;
                }

                var order = new Order
                {
                    UserID = userId,
                    SubTotal = subtotal,
                    DiscountAll = discountAll,
                    TaxAmount = subtotal * 0.1m, // Example 10% tax
                    ShippingFee = 10.0m, // Example flat fee
                    Status = OrderStatus.Pending,

                    OrderDetails = orderDetails
                };

                order.GrandTotal = order.SubTotal - order.DiscountAll + order.TaxAmount + order.ShippingFee;

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();

                if (appliedCoupon != null)
                {
                    await _couponService.UseCouponAsync(appliedCoupon.CouponID, order.OrderID, discountAll - dto.DiscountAll);
                }

                // Automatically create shipping record
                var shipping = new Shipping
                {
                    OrderID = order.OrderID,
                    Status = "Preparing",
                    Carrier = "Standard Courier"

                };
                _context.Shippings.Add(shipping);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
                return order;
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<Order?> GetOrderByIdAsync(int orderId)
        {
            return await _context.Orders
                .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Product)
                .Include(o => o.Payments)
                .Include(o => o.Shipping)
                .FirstOrDefaultAsync(o => o.OrderID == orderId);
        }

        public async Task<IEnumerable<Order>> GetUserOrdersAsync(int userId)
        {
            return await _context.Orders
                .Where(o => o.UserID == userId)
                .Include(o => o.OrderDetails)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
        }
    }
}
