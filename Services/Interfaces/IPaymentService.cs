using EcommerceAPI.DTOs;

namespace EcommerceAPI.Services.Interfaces
{
    public interface IPaymentService
    {
        Task<IEnumerable<PaymentDto>> GetAllPaymentsAsync();
        Task<PaymentDto?> GetPaymentByIdAsync(int id);
        Task<PaymentDto?> GetPaymentByOrderIdAsync(int orderId);
        Task<PaymentDto> CreatePaymentAsync(CreatePaymentDto dto);
        Task<bool> UpdatePaymentStatusAsync(int id, string status);
        Task<bool> DeletePaymentAsync(int id);
    }
}
