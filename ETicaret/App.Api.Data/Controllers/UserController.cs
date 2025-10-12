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
    public class UserController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public UserController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            try
            {
                var userId = int.Parse(User.FindFirst("UserId")?.Value ?? "0");
                var context = _unitOfWork.Repository<UserEntity>().GetContext();
                var user = await context.Users
                    .Include(u => u.Role)
                    .FirstOrDefaultAsync(u => u.Id == userId);

                if (user == null)
                {
                    return NotFound(new { message = "Kullanıcı bulunamadı." });
                }

                return Ok(new
                {
                    id = user.Id,
                    email = user.Email,
                    firstName = user.FirstName,
                    lastName = user.LastName,
                    role = user.Role.Name
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Profil bilgileri yüklenirken bir hata oluştu." });
            }
        }

        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateUserProfileRequest request)
        {
            try
            {
                var userId = int.Parse(User.FindFirst("UserId")?.Value ?? "0");
                var context = _unitOfWork.Repository<UserEntity>().GetContext();
                var user = await context.Users
                    .FirstOrDefaultAsync(u => u.Id == userId);

                if (user == null)
                {
                    return NotFound(new { message = "Kullanıcı bulunamadı." });
                }

                // Email değişikliği varsa kontrol et
                if (user.Email != request.Email)
                {
                    var existingUser = await context.Users
                        .FirstOrDefaultAsync(u => u.Email == request.Email && u.Id != userId);

                    if (existingUser != null)
                    {
                        return BadRequest(new { message = "Bu email adresi zaten kullanılıyor." });
                    }
                }

                user.FirstName = request.FirstName;
                user.LastName = request.LastName;
                user.Email = request.Email;

                await _unitOfWork.SaveChangesAsync();

                return Ok(new { message = "Profil bilgileri başarıyla güncellendi." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Profil güncellenirken bir hata oluştu." });
            }
        }

        [HttpGet("orders")]
        public async Task<IActionResult> GetUserOrders()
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

        [HttpGet("products")]
        [Authorize(Roles = "Seller,Admin")]
        public async Task<IActionResult> GetUserProducts()
        {
            try
            {
                var userId = int.Parse(User.FindFirst("UserId")?.Value ?? "0");
                var context = _unitOfWork.Repository<ProductEntity>().GetContext();
                var products = await context.Products
                    .Include(p => p.Category)
                    .Include(p => p.Images.Take(1))
                    .Where(p => p.SellerId == userId && p.Enabled)
                    .OrderByDescending(p => p.CreatedAt)
                    .ToListAsync();

                return Ok(products);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Ürünler yüklenirken bir hata oluştu." });
            }
        }

        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboard()
        {
            try
            {
                var userId = int.Parse(User.FindFirst("UserId")?.Value ?? "0");
                var context = _unitOfWork.Repository<UserEntity>().GetContext();
                var user = await context.Users
                    .Include(u => u.Role)
                    .FirstOrDefaultAsync(u => u.Id == userId);

                if (user == null)
                {
                    return NotFound(new { message = "Kullanıcı bulunamadı." });
                }

                var totalOrders = await context.Orders.CountAsync(o => o.UserId == userId);
                var totalProducts = await context.Products.CountAsync(p => p.SellerId == userId && p.Enabled);

                return Ok(new
                {
                    user = new
                    {
                        id = user.Id,
                        email = user.Email,
                        firstName = user.FirstName,
                        lastName = user.LastName,
                        role = user.Role.Name
                    },
                    totalOrders,
                    totalProducts
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Dashboard bilgileri yüklenirken bir hata oluştu." });
            }
        }
    }

    public class UpdateUserProfileRequest
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
    }
}
