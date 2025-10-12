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
    public class CategoryController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public CategoryController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAllCategories()
        {
            try
            {
                var categories = await _unitOfWork.Repository<CategoryEntity>()
                    .GetContext()
                    .Categories
                    .OrderBy(c => c.Name)
                    .Select(c => new
                    {
                        c.Id,
                        c.Name,
                        c.Description,
                        ProductCount = c.Products.Count
                    })
                    .ToListAsync();

                return Ok(categories);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Sunucu hatası: {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetCategoryById(int id)
        {
            try
            {
                var category = await _unitOfWork.Repository<CategoryEntity>()
                    .GetContext()
                    .Categories
                    .Where(c => c.Id == id)
                    .Select(c => new
                    {
                        c.Id,
                        c.Name,
                        c.Description,
                        Products = c.Products.Select(p => new
                        {
                            p.Id,
                            p.Name,
                            p.Price,
                            p.Stock,
                            p.IsActive
                        }).ToList()
                    })
                    .FirstOrDefaultAsync();

                if (category == null)
                {
                    return NotFound("Kategori bulunamadı");
                }

                return Ok(category);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Sunucu hatası: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateCategory([FromBody] CreateCategoryRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Name))
                {
                    return BadRequest("Kategori adı boş olamaz");
                }

                // Aynı isimde kategori var mı kontrol et
                var existingCategory = await _unitOfWork.Repository<CategoryEntity>()
                    .FirstOrDefaultAsync(c => c.Name.ToLower() == request.Name.ToLower());

                if (existingCategory != null)
                {
                    return BadRequest("Bu isimde bir kategori zaten mevcut");
                }

                var category = new CategoryEntity
                {
                    Name = request.Name.Trim(),
                    Description = request.Description?.Trim()
                };

                await _unitOfWork.Repository<CategoryEntity>().AddAsync(category);
                await _unitOfWork.SaveChangesAsync();

                return CreatedAtAction(nameof(GetCategoryById), new { id = category.Id }, category);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Sunucu hatası: {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCategory(int id, [FromBody] UpdateCategoryRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Name))
                {
                    return BadRequest("Kategori adı boş olamaz");
                }

                var category = await _unitOfWork.Repository<CategoryEntity>().GetByIdAsync(id);
                if (category == null)
                {
                    return NotFound("Kategori bulunamadı");
                }

                // Aynı isimde başka kategori var mı kontrol et (kendisi hariç)
                var existingCategory = await _unitOfWork.Repository<CategoryEntity>()
                    .FirstOrDefaultAsync(c => c.Id != id && c.Name.ToLower() == request.Name.ToLower());

                if (existingCategory != null)
                {
                    return BadRequest("Bu isimde bir kategori zaten mevcut");
                }

                category.Name = request.Name.Trim();
                if (!string.IsNullOrWhiteSpace(request.Description))
                    category.Description = request.Description.Trim();

                await _unitOfWork.Repository<CategoryEntity>().UpdateAsync(category);
                await _unitOfWork.SaveChangesAsync();

                return Ok("Kategori başarıyla güncellendi");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Sunucu hatası: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            try
            {
                var category = await _unitOfWork.Repository<CategoryEntity>().GetByIdAsync(id);
                if (category == null)
                {
                    return NotFound("Kategori bulunamadı");
                }

                // Kategoriye ait ürün var mı kontrol et
                var hasProducts = await _unitOfWork.Repository<ProductEntity>()
                    .AnyAsync(p => p.CategoryId == id);

                if (hasProducts)
                {
                    return BadRequest("Bu kategoriye ait ürünler bulunduğu için silinemez");
                }

                await _unitOfWork.Repository<CategoryEntity>().RemoveAsync(category);
                await _unitOfWork.SaveChangesAsync();

                return Ok("Kategori başarıyla silindi");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Sunucu hatası: {ex.Message}");
            }
        }

        [HttpGet("with-product-count")]
        public async Task<IActionResult> GetCategoriesWithProductCount()
        {
            try
            {
                var categories = await _unitOfWork.Repository<CategoryEntity>()
                    .GetContext()
                    .Categories
                    .OrderBy(c => c.Name)
                    .Select(c => new
                    {
                        c.Id,
                        c.Name,
                        c.Description,
                        ActiveProductCount = c.Products.Count(p => p.IsActive),
                        TotalProductCount = c.Products.Count
                    })
                    .ToListAsync();

                return Ok(categories);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Sunucu hatası: {ex.Message}");
            }
        }
    }

    public class CreateCategoryRequest
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
    }

    public class UpdateCategoryRequest
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
    }
}
