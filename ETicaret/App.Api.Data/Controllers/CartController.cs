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
    public class CartController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public CartController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public async Task<IActionResult> GetCart()
        {
            try
            {
                var userId = int.Parse(User.FindFirst("UserId")?.Value ?? "0");
                var context = _unitOfWork.Repository<CartItemEntity>().GetContext();
                var cartItems = await context.CartItems
                    .Include(ci => ci.Product)
                    .ThenInclude(p => p.Category)
                    .Include(ci => ci.Product.Images.Take(1))
                    .Where(ci => ci.UserId == userId)
                    .ToListAsync();

                var totalAmount = cartItems.Sum(ci => ci.Product.Price * ci.Quantity);

                return Ok(new
                {
                    items = cartItems,
                    totalAmount
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Sepet yüklenirken bir hata oluştu." });
            }
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddToCart([FromBody] AddToCartRequest request)
        {
            try
            {
                var userId = int.Parse(User.FindFirst("UserId")?.Value ?? "0");
                var context = _unitOfWork.Repository<ProductEntity>().GetContext();
                var product = await context.Products
                    .FirstOrDefaultAsync(p => p.Id == request.ProductId && p.Enabled);

                if (product == null)
                {
                    return NotFound(new { message = "Ürün bulunamadı." });
                }

                if (product.StockAmount < request.Quantity)
                {
                    return BadRequest(new { message = "Yetersiz stok." });
                }

                // Sepette zaten var mı kontrol et
                var existingCartItem = await context.CartItems
                    .FirstOrDefaultAsync(ci => ci.UserId == userId && ci.ProductId == request.ProductId);

                if (existingCartItem != null)
                {
                    // Miktarı güncelle
                    existingCartItem.Quantity += request.Quantity;
                    if (existingCartItem.Quantity > product.StockAmount)
                    {
                        existingCartItem.Quantity = product.StockAmount;
                    }
                }
                else
                {
                    // Yeni sepet öğesi ekle
                    var cartItem = new CartItemEntity
                    {
                        UserId = userId,
                        ProductId = request.ProductId,
                        Quantity = request.Quantity,
                        CreatedAt = DateTime.UtcNow
                    };

                    await _unitOfWork.Repository<CartItemEntity>().AddAsync(cartItem);
                }

                return Ok(new { message = "Ürün sepete eklendi." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Ürün sepete eklenirken bir hata oluştu." });
            }
        }

        [HttpPut("{cartItemId}")]
        public async Task<IActionResult> UpdateCartItem(int cartItemId, [FromBody] UpdateCartItemRequest request)
        {
            try
            {
                if (request.Quantity < 1)
                {
                    return BadRequest(new { message = "Geçersiz ürün miktarı." });
                }

                var userId = int.Parse(User.FindFirst("UserId")?.Value ?? "0");
                var context = _unitOfWork.Repository<CartItemEntity>().GetContext();
                var cartItem = await context.CartItems
                    .Include(ci => ci.Product)
                    .FirstOrDefaultAsync(ci => ci.Id == cartItemId && ci.UserId == userId);

                if (cartItem == null)
                {
                    return NotFound(new { message = "Sepet öğesi bulunamadı." });
                }

                if (cartItem.Product.StockAmount < request.Quantity)
                {
                    return BadRequest(new { message = "Yetersiz stok." });
                }

                cartItem.Quantity = request.Quantity;
                await _unitOfWork.SaveChangesAsync();

                return Ok(new { message = "Sepet güncellendi." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Sepet güncellenirken bir hata oluştu." });
            }
        }

        [HttpDelete("{cartItemId}")]
        public async Task<IActionResult> RemoveFromCart(int cartItemId)
        {
            try
            {
                var userId = int.Parse(User.FindFirst("UserId")?.Value ?? "0");
                var context = _unitOfWork.Repository<CartItemEntity>().GetContext();
                var cartItem = await context.CartItems
                    .FirstOrDefaultAsync(ci => ci.Id == cartItemId && ci.UserId == userId);

                if (cartItem == null)
                {
                    return NotFound(new { message = "Sepet öğesi bulunamadı." });
                }

                await _unitOfWork.Repository<CartItemEntity>().RemoveAsync(cartItem);

                return Ok(new { message = "Ürün sepetten kaldırıldı." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Ürün sepetten kaldırılırken bir hata oluştu." });
            }
        }

        [HttpDelete("clear")]
        public async Task<IActionResult> ClearCart()
        {
            try
            {
                var userId = int.Parse(User.FindFirst("UserId")?.Value ?? "0");
                var context = _unitOfWork.Repository<CartItemEntity>().GetContext();
                var cartItems = await context.CartItems
                    .Where(ci => ci.UserId == userId)
                    .ToListAsync();

                await _unitOfWork.Repository<CartItemEntity>().RemoveRangeAsync(cartItems);

                return Ok(new { message = "Sepet temizlendi." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Sepet temizlenirken bir hata oluştu." });
            }
        }
    }

    public class AddToCartRequest
    {
        public int ProductId { get; set; }
        public byte Quantity { get; set; }
    }

    public class UpdateCartItemRequest
    {
        public byte Quantity { get; set; }
    }
}
