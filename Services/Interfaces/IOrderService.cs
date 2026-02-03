using EcommerceAPI.Models;
using EcommerceAPI.DTOs;

namespace EcommerceAPI.Services.Interfaces
{
    public interface IOrderService
    {
        Task<Order> CreateOrderAsync(int userId, CreateOrderDto dto, string? couponCode = null);
        Task<Order?> GetOrderByIdAsync(int orderId);
        Task<IEnumerable<Order>> GetUserOrdersAsync(int userId);
    }
}
