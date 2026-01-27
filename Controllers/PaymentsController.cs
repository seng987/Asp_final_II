using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EcommerceAPI.Data;
using EcommerceAPI.Models;
using EcommerceAPI.DTOs;

namespace EcommerceAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentsController : ControllerBase
    {
        private readonly EcommerceDbContext _context;

        public PaymentsController(EcommerceDbContext context)
        {
            _context = context;
        }

        // GET: api/Payments
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PaymentDto>>> GetPayments()
        {
            var payments = await _context.Payments
                .Select(p => new PaymentDto
                {
                    PaymentID = p.PaymentID,
                    OrderID = p.OrderID,
                    PaymentType = p.PaymentType,
                    PaymentStatus = p.PaymentStatus
                })
                .ToListAsync();

            return Ok(payments);
        }

        // GET: api/Payments/5
        [HttpGet("{id}")]
        public async Task<ActionResult<PaymentDto>> GetPayment(int id)
        {
            var payment = await _context.Payments.FindAsync(id);

            if (payment == null)
            {
                return NotFound();
            }

            var paymentDto = new PaymentDto
            {
                PaymentID = payment.PaymentID,
                OrderID = payment.OrderID,
                PaymentType = payment.PaymentType,
                PaymentStatus = payment.PaymentStatus
            };

            return Ok(paymentDto);
        }

        // GET: api/Payments/order/5
        [HttpGet("order/{orderId}")]
        public async Task<ActionResult<PaymentDto>> GetPaymentByOrder(int orderId)
        {
            var payment = await _context.Payments
                .FirstOrDefaultAsync(p => p.OrderID == orderId);

            if (payment == null)
            {
                return NotFound();
            }

            var paymentDto = new PaymentDto
            {
                PaymentID = payment.PaymentID,
                OrderID = payment.OrderID,
                PaymentType = payment.PaymentType,
                PaymentStatus = payment.PaymentStatus
            };

            return Ok(paymentDto);
        }

        // POST: api/Payments
        [HttpPost]
        public async Task<ActionResult<PaymentDto>> CreatePayment(CreatePaymentDto createDto)
        {
            // Check if order exists
            var order = await _context.Orders.FindAsync(createDto.OrderID);
            if (order == null)
            {
                return NotFound("Order not found");
            }

            // Check if payment already exists for this order
            if (await _context.Payments.AnyAsync(p => p.OrderID == createDto.OrderID))
            {
                return BadRequest("Payment already exists for this order");
            }

            var payment = new Payment
            {
                OrderID = createDto.OrderID,
                PaymentType = createDto.PaymentType,
                PaymentStatus = "Pending"
            };

            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();

            var paymentDto = new PaymentDto
            {
                PaymentID = payment.PaymentID,
                OrderID = payment.OrderID,
                PaymentType = payment.PaymentType,
                PaymentStatus = payment.PaymentStatus
            };

            return CreatedAtAction(nameof(GetPayment), new { id = payment.PaymentID }, paymentDto);
        }

        // PUT: api/Payments/5/status
        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdatePaymentStatus(int id, UpdatePaymentStatusDto updateDto)
        {
            var payment = await _context.Payments.FindAsync(id);

            if (payment == null)
            {
                return NotFound();
            }

            payment.PaymentStatus = updateDto.PaymentStatus;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Payments/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePayment(int id)
        {
            var payment = await _context.Payments.FindAsync(id);
            if (payment == null)
            {
                return NotFound();
            }

            _context.Payments.Remove(payment);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
