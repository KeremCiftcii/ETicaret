using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using App.Data.Interfaces;
using App.Data.Entities;

namespace App.Api.Data.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public AdminController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboard()
        {
            try
            {
                var context = _unitOfWork.Repository<UserEntity>().GetContext();
                var totalUsers = await context.Users.CountAsync();
                var totalProducts = await context.Products.Where(p => p.Enabled).CountAsync();
                var totalOrders = await context.Orders.CountAsync();
                var totalCategories = await context.Categories.CountAsync();
                var pendingComments = await context.ProductComments.Where(c => !c.IsConfirmed).CountAsync();
                var pendingSellerRequests = await context.Users
                    .Where(u => u.RoleId == 1 && u.Enabled) // Buyer rolündeki aktif kullanıcılar
                    .CountAsync();

                return Ok(new
                {
                    totalUsers,
                    totalProducts,
                    totalOrders,
                    totalCategories,
                    pendingComments,
                    pendingSellerRequests
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Dashboard bilgileri yüklenirken bir hata oluştu." });
            }
        }

        [HttpGet("categories")]
        public async Task<IActionResult> GetCategories()
        {
            try
            {
                var context = _unitOfWork.Repository<CategoryEntity>().GetContext();
                var categories = await context.Categories.ToListAsync();

                return Ok(categories);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Kategoriler yüklenirken bir hata oluştu." });
            }
        }

        [HttpPost("categories")]
        public async Task<IActionResult> CreateCategory([FromBody] CreateCategoryRequest request)
        {
            try
            {
                var category = new CategoryEntity
                {
                    Name = request.Name,
                    Description = request.Description,
                    CreatedAt = DateTime.UtcNow
                };

                await _unitOfWork.Repository<CategoryEntity>().AddAsync(category);

                return CreatedAtAction(nameof(GetCategories), category);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Kategori oluşturulurken bir hata oluştu." });
            }
        }

        [HttpPut("categories/{id}")]
        public async Task<IActionResult> UpdateCategory(int id, [FromBody] UpdateCategoryRequest request)
        {
            try
            {
                var context = _unitOfWork.Repository<CategoryEntity>().GetContext();
                var category = await context.Categories.FirstOrDefaultAsync(c => c.Id == id);

                if (category == null)
                {
                    return NotFound(new { message = "Kategori bulunamadı." });
                }

                category.Name = request.Name;
                category.Description = request.Description;

                await _unitOfWork.SaveChangesAsync();

                return Ok(category);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Kategori güncellenirken bir hata oluştu." });
            }
        }

        [HttpDelete("categories/{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            try
            {
                var context = _unitOfWork.Repository<CategoryEntity>().GetContext();
                var category = await context.Categories.FirstOrDefaultAsync(c => c.Id == id);

                if (category == null)
                {
                    return NotFound(new { message = "Kategori bulunamadı." });
                }

                // Soft delete - kategoriyi pasif yap
                await _unitOfWork.SaveChangesAsync();

                return Ok(new { message = "Kategori başarıyla silindi." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Kategori silinirken bir hata oluştu." });
            }
        }

        [HttpGet("users")]
        public async Task<IActionResult> GetUsers()
        {
            try
            {
                var context = _unitOfWork.Repository<UserEntity>().GetContext();
                var users = await context.Users
                    .Include(u => u.Role)
                    .ToListAsync();

                return Ok(users);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Kullanıcılar yüklenirken bir hata oluştu." });
            }
        }

        [HttpPost("users/{id}/approve")]
        public async Task<IActionResult> ApproveUser(int id)
        {
            try
            {
                var context = _unitOfWork.Repository<UserEntity>().GetContext();
                var user = await context.Users.FirstOrDefaultAsync(u => u.Id == id);

                if (user == null)
                {
                    return NotFound(new { message = "Kullanıcı bulunamadı." });
                }

                user.Enabled = true;
                await _unitOfWork.SaveChangesAsync();

                return Ok(new { message = "Kullanıcı onaylandı." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Kullanıcı onaylanırken bir hata oluştu." });
            }
        }

        [HttpGet("comments")]
        public async Task<IActionResult> GetComments()
        {
            try
            {
                var context = _unitOfWork.Repository<ProductCommentEntity>().GetContext();
                var comments = await context.ProductComments
                    .Include(c => c.User)
                    .Include(c => c.Product)
                    .Where(c => !c.IsConfirmed)
                    .OrderByDescending(c => c.CreatedAt)
                    .ToListAsync();

                return Ok(comments);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Yorumlar yüklenirken bir hata oluştu." });
            }
        }

        [HttpPost("comments/{id}/approve")]
        public async Task<IActionResult> ApproveComment(int id)
        {
            try
            {
                var context = _unitOfWork.Repository<ProductCommentEntity>().GetContext();
                var comment = await context.ProductComments.FirstOrDefaultAsync(c => c.Id == id);

                if (comment == null)
                {
                    return NotFound(new { message = "Yorum bulunamadı." });
                }

                comment.IsConfirmed = true;
                await _unitOfWork.SaveChangesAsync();

                return Ok(new { message = "Yorum onaylandı." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Yorum onaylanırken bir hata oluştu." });
            }
        }
    }


}
