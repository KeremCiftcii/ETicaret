using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using App.Data.Interfaces;
using App.Data.Entities;

namespace App.Api.Data.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HomeController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public HomeController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetHomeData()
        {
            try
            {
                var context = _unitOfWork.Repository<ProductEntity>().GetContext();
                
                // Ana sayfa için öne çıkan ürünleri getir
                var featuredProducts = await context.Products
                    .Include(p => p.Category)
                    .Include(p => p.Images.Take(1))
                    .Where(p => p.Enabled)
                    .OrderByDescending(p => p.CreatedAt)
                    .Take(8)
                    .ToListAsync();

                // Kategorileri getir
                var categories = await context.Categories
                    .Where(c => c.Products.Any(p => p.Enabled))
                    .Take(6)
                    .ToListAsync();

                return Ok(new
                {
                    featuredProducts,
                    categories
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Ana sayfa verileri yüklenirken bir hata oluştu." });
            }
        }

        [HttpGet("listing")]
        [AllowAnonymous]
        public async Task<IActionResult> GetListing([FromQuery] string? search, [FromQuery] int? categoryId, [FromQuery] int page = 1, [FromQuery] int pageSize = 12)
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

                var totalCount = await query.CountAsync();
                var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

                var products = await query
                    .OrderByDescending(p => p.CreatedAt)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                return Ok(new
                {
                    products,
                    pagination = new
                    {
                        currentPage = page,
                        totalPages,
                        totalCount,
                        pageSize
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Ürün listesi yüklenirken bir hata oluştu." });
            }
        }

        [HttpGet("about")]
        [AllowAnonymous]
        public IActionResult GetAbout()
        {
            return Ok(new
            {
                title = "Hakkımızda",
                content = "ETicaret uygulamamız, güvenli ve kolay alışveriş deneyimi sunmayı hedeflemektedir.",
                founded = "2024",
                mission = "Müşteri memnuniyeti odaklı hizmet vermek"
            });
        }

        [HttpGet("contact")]
        [AllowAnonymous]
        public IActionResult GetContact()
        {
            return Ok(new
            {
                title = "İletişim",
                email = "info@eticaret.com",
                phone = "+90 212 123 45 67",
                address = "İstanbul, Türkiye",
                workingHours = "Pazartesi - Cuma: 09:00 - 18:00"
            });
        }
    }
}
