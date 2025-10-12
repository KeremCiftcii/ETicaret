using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using App.Data.Interfaces;
using App.Data.Entities;

namespace App.Api.Data.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class OrderController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public OrderController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public async Task<IActionResult> GetOrders()
        {
            try
            {
                var userId = int.Parse(User.FindFirst("UserId")?.Value ?? "0");
                var context = _unitOfWork.Repository<OrderEntity>().GetContext();
                var orders = await context.Orders
                    .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                    .Where(o => o.UserId == userId)
                    .OrderByDescending(o => o.CreatedAt)
                    .ToListAsync();

                return Ok(orders);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Siparişler yüklenirken bir hata oluştu." });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrder(int id)
        {
            try
            {
                var userId = int.Parse(User.FindFirst("UserId")?.Value ?? "0");
                var context = _unitOfWork.Repository<OrderEntity>().GetContext();
                var order = await context.Orders
                    .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                    .ThenInclude(p => p.Category)
                    .FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);

                if (order == null)
                {
                    return NotFound(new { message = "Sipariş bulunamadı." });
                }

                return Ok(order);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Sipariş yüklenirken bir hata oluştu." });
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest request)
        {
            try
            {
                var userId = int.Parse(User.FindFirst("UserId")?.Value ?? "0");
                var context = _unitOfWork.Repository<CartItemEntity>().GetContext();
                var cartItems = await context.CartItems
                    .Include(ci => ci.Product)
                    .Where(ci => ci.UserId == userId)
                    .ToListAsync();

                if (!cartItems.Any())
                {
                    return BadRequest(new { message = "Sepetiniz boş." });
                }

                // Stok kontrolü
                foreach (var cartItem in cartItems)
                {
                    if (cartItem.Product.StockAmount < cartItem.Quantity)
                    {
                        return BadRequest(new { message = $"{cartItem.Product.Name} ürününde yetersiz stok." });
                    }
                }

                // Sipariş oluştur
                var order = new OrderEntity
                {
                    UserId = userId,
                    OrderCode = GenerateOrderCode(),
                    Address = request.ShippingAddress,
                    CreatedAt = DateTime.UtcNow
                };

                await _unitOfWork.Repository<OrderEntity>().AddAsync(order);

                // Sipariş öğelerini oluştur
                var orderItems = new List<OrderItemEntity>();
                foreach (var cartItem in cartItems)
                {
                    var orderItem = new OrderItemEntity
                    {
                        OrderId = order.Id,
                        ProductId = cartItem.ProductId,
                        Quantity = cartItem.Quantity,
                        UnitPrice = cartItem.Product.Price,
                        CreatedAt = DateTime.UtcNow
                    };

                    orderItems.Add(orderItem);

                    // Stok güncelle
                    cartItem.Product.StockAmount -= cartItem.Quantity;
                }

                await _unitOfWork.Repository<OrderItemEntity>().AddRangeAsync(orderItems);

                // Sepeti temizle
                await _unitOfWork.Repository<CartItemEntity>().RemoveRangeAsync(cartItems);

                return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, new
                {
                    message = $"Siparişiniz başarıyla oluşturuldu. Sipariş kodu: {order.OrderCode}",
                    orderId = order.Id,
                    orderCode = order.OrderCode
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Sipariş oluşturulurken bir hata oluştu." });
            }
        }

        private string GenerateOrderCode()
        {
            return $"ORD-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";
        }
    }

    public class CreateOrderRequest
    {
        public string ShippingAddress { get; set; } = string.Empty;
    }
}
