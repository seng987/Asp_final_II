using EcommerceAPI.Data;
using EcommerceAPI.Models;
using EcommerceAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EcommerceAPI.Services.Implementations
{
    public class CouponService : ICouponService
    {
        private readonly EcommerceDbContext _context;

        public CouponService(EcommerceDbContext context)
        {
            _context = context;
        }

        public async Task<(bool IsValid, string Message, Coupon? Coupon)> ValidateCouponAsync(string couponCode, decimal orderAmount)
        {
            var coupon = await _context.Coupons.FirstOrDefaultAsync(c => c.CouponCode == couponCode && c.IsActive);

            if (coupon == null)
                return (false, "Invalid coupon code", null);

            if ((coupon.ValidFrom.HasValue && DateTime.UtcNow < coupon.ValidFrom.Value) || 
                (coupon.ValidUntil.HasValue && DateTime.UtcNow > coupon.ValidUntil.Value))
                return (false, "Coupon is expired", null);


            if (coupon.UsageLimit.HasValue && coupon.UsedCount >= coupon.UsageLimit.Value)
                return (false, "Coupon usage limit reached", null);

            if (orderAmount < coupon.MinOrderAmount)
                return (false, $"Minimum order amount of {coupon.MinOrderAmount} required", null);

            return (true, "Valid coupon", coupon);
        }

        public async Task UseCouponAsync(int couponId, int orderId, decimal discountApplied)
        {
            var coupon = await _context.Coupons.FindAsync(couponId);
            if (coupon == null) return;

            coupon.UsedCount++;

            var orderCoupon = new OrderCoupon
            {
                OrderID = orderId,
                CouponID = couponId,
                DiscountApplied = discountApplied
            };

            _context.OrderCoupons.Add(orderCoupon);
            await _context.SaveChangesAsync();
        }
    }
}
