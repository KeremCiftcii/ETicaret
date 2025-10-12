using Ardalis.Result;
using App.Models.DTO.Category;

namespace App.Services.Abstract
{
    /// <summary>
    /// Kategori işlemleri için servis interface'i (CRUD operasyonları)
    /// </summary>
    public interface ICategoryService
    {
        /// <summary>
        /// Tüm kategorileri getirir
        /// </summary>
        /// <returns>Kategori listesi</returns>
        Task<Result<List<CategoryDto>>> GetAllCategoriesAsync();

        /// <summary>
        /// Belirtilen ID'ye sahip kategoriyi getirir
        /// </summary>
        /// <param name="id">Kategori ID'si</param>
        /// <returns>Kategori bilgileri</returns>
        Task<Result<CategoryDto>> GetCategoryByIdAsync(int id);

        /// <summary>
        /// Yeni kategori oluşturur
        /// </summary>
        /// <param name="request">Kategori oluşturma bilgileri</param>
        /// <returns>Oluşturulan kategori bilgileri</returns>
        Task<Result<CategoryDto>> CreateCategoryAsync(CreateCategoryRequestDto request);

        /// <summary>
        /// Mevcut kategoriyi günceller
        /// </summary>
        /// <param name="id">Güncellenecek kategori ID'si</param>
        /// <param name="request">Güncelleme bilgileri</param>
        /// <returns>Güncelleme işlemi sonucu</returns>
        Task<Result<bool>> UpdateCategoryAsync(int id, UpdateCategoryRequestDto request);

        /// <summary>
        /// Kategoriyi siler (soft delete)
        /// </summary>
        /// <param name="id">Silinecek kategori ID'si</param>
        /// <returns>Silme işlemi sonucu</returns>
        Task<Result<bool>> DeleteCategoryAsync(int id);
    }
}
