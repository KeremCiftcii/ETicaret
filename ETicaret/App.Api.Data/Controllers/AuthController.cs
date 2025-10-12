using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using App.Data.Interfaces;
using App.Data.Entities;
using App.Api.Data.Helpers;
using BCrypt.Net;

namespace App.Api.Data.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly JwtHelper _jwtHelper;

        public AuthController(IUnitOfWork unitOfWork, JwtHelper jwtHelper)
        {
            _unitOfWork = unitOfWork;
            _jwtHelper = jwtHelper;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            try
            {
                if (string.IsNullOrEmpty(request.Email) || string.IsNullOrEmpty(request.Password))
                {
                    return BadRequest(new { message = "Email ve şifre gereklidir." });
                }

                var user = await _unitOfWork.Repository<UserEntity>()
                    .FirstOrDefaultAsync(u => u.Email == request.Email && u.Enabled);

                if (user == null)
                {
                    return NotFound(new { message = "Kullanıcı bulunamadı." });
                }

                if (!BCrypt.Net.BCrypt.Verify(request.Password, user.Password))
                {
                    return NotFound(new { message = "Geçersiz email veya şifre." });
                }

                var userContext = _unitOfWork.Repository<UserEntity>().GetContext();
                var userWithRole = await userContext.Users
                    .Include(u => u.Role)
                    .FirstOrDefaultAsync(u => u.Id == user.Id);

                if (userWithRole?.Role == null)
                {
                    return BadRequest(new { message = "Kullanıcı rolü bulunamadı." });
                }

                var token = _jwtHelper.GenerateToken(userWithRole, userWithRole.Role);

                return Ok(new
                {
                    token = token,
                    user = new
                    {
                        id = userWithRole.Id,
                        email = userWithRole.Email,
                        firstName = userWithRole.FirstName,
                        lastName = userWithRole.LastName,
                        role = userWithRole.Role.Name
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Giriş sırasında bir hata oluştu." });
            }
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            try
            {
                if (string.IsNullOrEmpty(request.Email) || string.IsNullOrEmpty(request.Password))
                {
                    return BadRequest(new { message = "Email ve şifre gereklidir." });
                }

                var existingUser = await _unitOfWork.Repository<UserEntity>()
                    .FirstOrDefaultAsync(u => u.Email == request.Email);

                if (existingUser != null)
                {
                    return BadRequest(new { message = "Bu email adresi zaten kullanılıyor." });
                }

                var user = new UserEntity
                {
                    Email = request.Email,
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    Password = BCrypt.Net.BCrypt.HashPassword(request.Password),
                    RoleId = 1, // Buyer rolü
                    Enabled = true,
                    CreatedAt = DateTime.UtcNow
                };

                await _unitOfWork.Repository<UserEntity>().AddAsync(user);

                return CreatedAtAction(nameof(Login), new { message = "Kayıt başarıyla tamamlandı." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Kayıt sırasında bir hata oluştu." });
            }
        }
    }

    public class LoginRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class RegisterRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
    }
}
