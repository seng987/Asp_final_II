using EcommerceAPI.Data;
using EcommerceAPI.Models;
using EcommerceAPI.DTOs;
using EcommerceAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EcommerceAPI.Services.Implementations
{
    public class PaymentService : IPaymentService
    {
        private readonly EcommerceDbContext _context;

        public PaymentService(EcommerceDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PaymentDto>> GetAllPaymentsAsync()
        {
            return await _context.Payments
                .Select(p => MapToDto(p))
                .ToListAsync();
        }

        public async Task<PaymentDto?> GetPaymentByIdAsync(int id)
        {
            var payment = await _context.Payments.FindAsync(id);
            return payment != null ? MapToDto(payment) : null;
        }

        public async Task<PaymentDto?> GetPaymentByOrderIdAsync(int orderId)
        {
            var payment = await _context.Payments
                .FirstOrDefaultAsync(p => p.OrderID == orderId);

            return payment != null ? MapToDto(payment) : null;
        }

        public async Task<PaymentDto> CreatePaymentAsync(CreatePaymentDto dto)
        {
            if (!await _context.Orders.AnyAsync(o => o.OrderID == dto.OrderID))
                throw new Exception("Order not found");

            if (await _context.Payments.AnyAsync(p => p.OrderID == dto.OrderID))
                throw new Exception("Payment already exists for this order");

            var payment = new Payment
            {
                OrderID = dto.OrderID,
                PaymentType = dto.PaymentType,
                PaymentStatus = "Pending"
            };

            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();

            return MapToDto(payment);
        }

        public async Task<bool> UpdatePaymentStatusAsync(int id, string status)
        {
            var payment = await _context.Payments.FindAsync(id);
            if (payment == null) return false;

            payment.PaymentStatus = status;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeletePaymentAsync(int id)
        {
            var payment = await _context.Payments.FindAsync(id);
            if (payment == null) return false;

            _context.Payments.Remove(payment);
            await _context.SaveChangesAsync();
            return true;
        }

        private static PaymentDto MapToDto(Payment p)
        {
            return new PaymentDto
            {
                PaymentID = p.PaymentID,
                OrderID = p.OrderID,
                PaymentType = p.PaymentType,
                PaymentStatus = p.PaymentStatus
            };
        }
    }
}
