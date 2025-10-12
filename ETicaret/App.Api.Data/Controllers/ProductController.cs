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
    public class ProductController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProductController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetProducts([FromQuery] string? search, [FromQuery] int? categoryId)
        {
            try
            {
                var context = _unitOfWork.Repository<ProductEntity>().GetContext();
                var query = context.Products
                    .Include(p => p.Category)
                    .Include(p => p.Images.Take(1))
                    .Where(p => p.Enabled);

                if (!string.IsNullOrEmpty(search))
                {
                    query = query.Where(p => p.Name.Contains(search) || p.Details.Contains(search));
                }

                if (categoryId.HasValue)
                {
                    query = query.Where(p => p.CategoryId == categoryId.Value);
                }

                var products = await query
                    .OrderByDescending(p => p.CreatedAt)
                    .ToListAsync();

                return Ok(products);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Ürünler yüklenirken bir hata oluştu." });
            }
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetProduct(int id)
        {
            try
            {
                var context = _unitOfWork.Repository<ProductEntity>().GetContext();
                var product = await context.Products
                    .Include(p => p.Category)
                    .Include(p => p.Images)
                    .Include(p => p.Comments.Where(c => c.IsConfirmed))
                    .ThenInclude(c => c.User)
                    .FirstOrDefaultAsync(p => p.Id == id && p.Enabled);

                if (product == null)
                {
                    return NotFound(new { message = "Ürün bulunamadı." });
                }

                return Ok(product);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Ürün yüklenirken bir hata oluştu." });
            }
        }

        [HttpPost]
        [Authorize(Roles = "Seller,Admin")]
        public async Task<IActionResult> CreateProduct([FromBody] CreateProductRequest request)
        {
            try
            {
                var userId = int.Parse(User.FindFirst("UserId")?.Value ?? "0");

                var product = new ProductEntity
                {
                    Name = request.Title,
                    Details = request.Description,
                    Price = request.Price,
                    StockAmount = (byte)request.Stock,
                    CategoryId = request.CategoryId,
                    SellerId = userId,
                    Enabled = true,
                    CreatedAt = DateTime.UtcNow
                };

                await _unitOfWork.Repository<ProductEntity>().AddAsync(product);

                return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Ürün oluşturulurken bir hata oluştu." });
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Seller,Admin")]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] UpdateProductRequest request)
        {
            try
            {
                var userId = int.Parse(User.FindFirst("UserId")?.Value ?? "0");
                var context = _unitOfWork.Repository<ProductEntity>().GetContext();
                var product = await context.Products
                    .FirstOrDefaultAsync(p => p.Id == id && p.SellerId == userId && p.Enabled);

                if (product == null)
                {
                    return NotFound(new { message = "Ürün bulunamadı." });
                }

                product.Name = request.Title;
                product.Details = request.Description;
                product.Price = request.Price;
                product.StockAmount = (byte)request.Stock;
                product.CategoryId = request.CategoryId;

                await _unitOfWork.SaveChangesAsync();

                return Ok(product);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Ürün güncellenirken bir hata oluştu." });
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Seller,Admin")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            try
            {
                var userId = int.Parse(User.FindFirst("UserId")?.Value ?? "0");
                var context = _unitOfWork.Repository<ProductEntity>().GetContext();
                var product = await context.Products
                    .FirstOrDefaultAsync(p => p.Id == id && p.SellerId == userId && p.Enabled);

                if (product == null)
                {
                    return NotFound(new { message = "Ürün bulunamadı." });
                }

                product.Enabled = false;
                await _unitOfWork.SaveChangesAsync();

                return Ok(new { message = "Ürün başarıyla silindi." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Ürün silinirken bir hata oluştu." });
            }
        }

        [HttpGet("categories")]
        [AllowAnonymous]
        public async Task<IActionResult> GetCategories()
        {
            try
            {
                var context = _unitOfWork.Repository<CategoryEntity>().GetContext();
                var categories = await context.Categories
                    .Where(c => c.Products.Any(p => p.Enabled))
                    .ToListAsync();

                return Ok(categories);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Kategoriler yüklenirken bir hata oluştu." });
            }
        }
    }

    public class CreateProductRequest
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public int CategoryId { get; set; }
    }

    public class UpdateProductRequest
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public int CategoryId { get; set; }
    }
}
