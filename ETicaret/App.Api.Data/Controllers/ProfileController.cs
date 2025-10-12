using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using App.Data.Interfaces;
using App.Data.Entities;
using System.Security.Claims;

namespace App.Api.Data.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProfileController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProfileController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet("details")]
        public async Task<IActionResult> GetProfileDetails()
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userId) || !int.TryParse(userId, out int id))
                {
                    return BadRequest("Geçersiz kullanıcı kimliği");
                }

                var user = await _unitOfWork.Repository<UserEntity>().GetByIdAsync(id);
                if (user == null)
                {
                    return NotFound("Kullanıcı bulunamadı");
                }

                var role = await _unitOfWork.Repository<RoleEntity>().GetByIdAsync(user.RoleId);
                if (role == null)
                {
                    return NotFound("Kullanıcı rolü bulunamadı");
                }

                var profileData = new
                {
                    user.Id,
                    user.FirstName,
                    user.LastName,
                    user.Email,
                    user.Phone,
                    user.Address,
                    user.City,
                    user.Country,
                    user.PostalCode,
                    user.CreatedAt,
                    RoleName = role.Name
                };

                return Ok(profileData);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Sunucu hatası: {ex.Message}");
            }
        }

        [HttpPut("edit")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequest request)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userId) || !int.TryParse(userId, out int id))
                {
                    return BadRequest("Geçersiz kullanıcı kimliği");
                }

                var user = await _unitOfWork.Repository<UserEntity>().GetByIdAsync(id);
                if (user == null)
                {
                    return NotFound("Kullanıcı bulunamadı");
                }

                // Sadece profil bilgilerini güncelle, email ve şifre değiştirilemez
                if (!string.IsNullOrWhiteSpace(request.FirstName))
                    user.FirstName = request.FirstName;
                if (!string.IsNullOrWhiteSpace(request.LastName))
                    user.LastName = request.LastName;
                if (!string.IsNullOrWhiteSpace(request.Phone))
                    user.Phone = request.Phone;
                if (!string.IsNullOrWhiteSpace(request.Address))
                    user.Address = request.Address;
                if (!string.IsNullOrWhiteSpace(request.City))
                    user.City = request.City;
                if (!string.IsNullOrWhiteSpace(request.Country))
                    user.Country = request.Country;
                if (!string.IsNullOrWhiteSpace(request.PostalCode))
                    user.PostalCode = request.PostalCode;

                await _unitOfWork.Repository<UserEntity>().UpdateAsync(user);
                await _unitOfWork.SaveChangesAsync();

                return Ok("Profil başarıyla güncellendi");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Sunucu hatası: {ex.Message}");
            }
        }

        [HttpGet("my-orders")]
        public async Task<IActionResult> GetMyOrders()
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userId) || !int.TryParse(userId, out int id))
                {
                    return BadRequest("Geçersiz kullanıcı kimliği");
                }

                var orders = await _unitOfWork.Repository<OrderEntity>()
                    .GetContext()
                    .Orders
                    .Where(o => o.UserId == id)
                    .OrderByDescending(o => o.CreatedAt)
                    .Select(o => new
                    {
                        o.Id,
                        o.OrderNumber,
                        o.TotalAmount,
                        o.Status,
                        o.CreatedAt,
                        Items = o.OrderItems.Select(oi => new
                        {
                            oi.Product.Name,
                            oi.Quantity,
                            oi.UnitPrice
                        }).ToList()
                    })
                    .ToListAsync();

                return Ok(orders);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Sunucu hatası: {ex.Message}");
            }
        }

        [HttpGet("my-products")]
        public async Task<IActionResult> GetMyProducts()
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userId) || !int.TryParse(userId, out int id))
                {
                    return BadRequest("Geçersiz kullanıcı kimliği");
                }

                var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
                if (userRole != "Seller")
                {
                    return Forbid("Bu işlem sadece satıcılar için geçerlidir");
                }

                var products = await _unitOfWork.Repository<ProductEntity>()
                    .GetContext()
                    .Products
                    .Where(p => p.SellerId == id)
                    .OrderByDescending(p => p.CreatedAt)
                    .Select(p => new
                    {
                        p.Id,
                        p.Name,
                        p.Description,
                        p.Price,
                        p.Stock,
                        p.IsActive,
                        p.CreatedAt,
                        CategoryName = p.Category.Name,
                        ImageCount = p.ProductImages.Count
                    })
                    .ToListAsync();

                return Ok(products);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Sunucu hatası: {ex.Message}");
            }
        }

        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.CurrentPassword) || string.IsNullOrWhiteSpace(request.NewPassword))
                {
                    return BadRequest("Şifre alanları boş olamaz");
                }

                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userId) || !int.TryParse(userId, out int id))
                {
                    return BadRequest("Geçersiz kullanıcı kimliği");
                }

                var user = await _unitOfWork.Repository<UserEntity>().GetByIdAsync(id);
                if (user == null)
                {
                    return NotFound("Kullanıcı bulunamadı");
                }

                // Mevcut şifreyi doğrula
                if (!BCrypt.Net.BCrypt.Verify(request.CurrentPassword, user.PasswordHash))
                {
                    return BadRequest("Mevcut şifre yanlış");
                }

                // Yeni şifreyi hash'le
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
                await _unitOfWork.Repository<UserEntity>().UpdateAsync(user);
                await _unitOfWork.SaveChangesAsync();

                return Ok("Şifre başarıyla değiştirildi");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Sunucu hatası: {ex.Message}");
            }
        }
    }

    public class UpdateProfileRequest
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
        public string? PostalCode { get; set; }
    }

    public class ChangePasswordRequest
    {
        public string? CurrentPassword { get; set; }
        public string? NewPassword { get; set; }
    }
}
