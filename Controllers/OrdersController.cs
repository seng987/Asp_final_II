using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EcommerceAPI.Data;
using EcommerceAPI.Models;
using EcommerceAPI.DTOs;
using EcommerceAPI.Services.Interfaces;

namespace EcommerceAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        // GET: api/Orders/user/5
        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<OrderDto>>> GetUserOrders(int userId)
        {
            var orders = await _orderService.GetUserOrdersAsync(userId);
            var orderDtos = orders.Select(o => MapToDto(o));
            return Ok(orderDtos);
        }

        // GET: api/Orders/5
        [HttpGet("{id}")]
        public async Task<ActionResult<OrderDto>> GetOrder(int id)
        {
            var order = await _orderService.GetOrderByIdAsync(id);

            if (order == null)
            {
                return NotFound();
            }

            return Ok(MapToDto(order));
        }

        // POST: api/Orders/user/5
        [HttpPost("user/{userId}")]
        public async Task<ActionResult<OrderDto>> CreateOrder(int userId, CreateOrderDto createDto, [FromQuery] string? couponCode = null)
        {
            try
            {
                var order = await _orderService.CreateOrderAsync(userId, createDto, couponCode);
                var fullOrder = await _orderService.GetOrderByIdAsync(order.OrderID);
                return CreatedAtAction(nameof(GetOrder), new { id = order.OrderID }, MapToDto(fullOrder!));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        private static OrderDto MapToDto(Order o)
        {
            return new OrderDto
            {
                OrderID = o.OrderID,
                UserID = o.UserID,
                OrderDate = o.CreatedAt,
                SubTotal = o.SubTotal,
                DiscountAll = o.DiscountAll,
                GrandTotal = o.GrandTotal,
                OrderDetails = o.OrderDetails?.Select(od => new OrderDetailDto
                {
                    OrderDetailID = od.OrderDetailID,
                    ProductID = od.ProductID,
                    ProductName = od.Product?.ProductName ?? "Unknown",
                    Quantity = od.Quantity,
                    UnitPrice = od.UnitPrice,
                    DiscountByItem = od.DiscountByItem,
                    LineTotal = od.LineTotal
                }).ToList() ?? new List<OrderDetailDto>(),
                Payment = o.Payments?.OrderByDescending(p => p.CreatedAt).Select(p => new PaymentDto
                {
                    PaymentID = p.PaymentID,
                    OrderID = p.OrderID,
                    PaymentType = p.PaymentType,
                    PaymentStatus = p.PaymentStatus
                }).FirstOrDefault()
            };
        }
    }
}

