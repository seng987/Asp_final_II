using EcommerceAPI.Models;

namespace EcommerceAPI.Services.Interfaces
{
    public interface ICouponService
    {
        Task<(bool IsValid, string Message, Coupon? Coupon)> ValidateCouponAsync(string couponCode, decimal orderAmount);
        Task UseCouponAsync(int couponId, int orderId, decimal discountApplied);
    }
}
