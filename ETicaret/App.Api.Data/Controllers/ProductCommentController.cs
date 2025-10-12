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
    public class ProductCommentController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProductCommentController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpPost]
        public async Task<IActionResult> CreateComment([FromBody] CreateCommentRequest request)
        {
            try
            {
                var userId = int.Parse(User.FindFirst("UserId")?.Value ?? "0");

                // Kullanıcının bu ürünü satın alıp almadığını kontrol et
                var context = _unitOfWork.Repository<OrderItemEntity>().GetContext();
                var hasOrdered = await context.OrderItems
                    .AnyAsync(oi => oi.ProductId == request.ProductId && oi.Order.UserId == userId);

                if (!hasOrdered)
                {
                    return BadRequest(new { message = "Sadece satın aldığınız ürünlere yorum yapabilirsiniz." });
                }

                var productComment = new ProductCommentEntity
                {
                    ProductId = request.ProductId,
                    UserId = userId,
                    Text = request.Text,
                    StarCount = request.StarCount,
                    IsConfirmed = false, // Admin onayı gerekli
                    CreatedAt = DateTime.UtcNow
                };

                await _unitOfWork.Repository<ProductCommentEntity>().AddAsync(productComment);

                return CreatedAtAction(nameof(GetComment), new { id = productComment.Id }, new
                {
                    message = "Yorumunuz başarıyla eklendi ve onay için gönderildi.",
                    commentId = productComment.Id
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Yorum eklenirken bir hata oluştu." });
            }
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetComment(int id)
        {
            try
            {
                var context = _unitOfWork.Repository<ProductCommentEntity>().GetContext();
                var comment = await context.ProductComments
                    .Include(c => c.User)
                    .Include(c => c.Product)
                    .FirstOrDefaultAsync(c => c.Id == id && c.IsConfirmed);

                if (comment == null)
                {
                    return NotFound(new { message = "Yorum bulunamadı." });
                }

                return Ok(comment);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Yorum yüklenirken bir hata oluştu." });
            }
        }

        [HttpGet("product/{productId}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetProductComments(int productId)
        {
            try
            {
                var context = _unitOfWork.Repository<ProductCommentEntity>().GetContext();
                var comments = await context.ProductComments
                    .Include(c => c.User)
                    .Where(c => c.ProductId == productId && c.IsConfirmed)
                    .OrderByDescending(c => c.CreatedAt)
                    .ToListAsync();

                return Ok(comments);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Yorumlar yüklenirken bir hata oluştu." });
            }
        }
    }

    public class CreateCommentRequest
    {
        public int ProductId { get; set; }
        public string Text { get; set; } = string.Empty;
        public byte StarCount { get; set; }
    }
}
