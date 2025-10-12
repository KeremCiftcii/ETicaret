using Ardalis.Result;
using App.Models.DTO.Category;
using App.Services.Abstract;
using System.Net.Http;
using System.Text.Json;

namespace App.Services.Concrete
{
    /// <summary>
    /// Kategori işlemlerini yöneten servis sınıfı (CRUD operasyonları)
    /// </summary>
    public class CategoryService : BaseService, ICategoryService
    {
        /// <summary>
        /// CategoryService constructor'ı - BaseService'e "DataAPI" client adını geçer
        /// </summary>
        /// <param name="httpClientFactory">HTTP client factory instance'ı</param>
        public CategoryService(IHttpClientFactory httpClientFactory) : base(httpClientFactory, "DataAPI")
        {
        }

        /// <summary>
        /// Tüm kategorileri getirir
        /// </summary>
        /// <returns>Kategori listesi</returns>
        public async Task<Result<List<CategoryDto>>> GetAllCategoriesAsync()
        {
            try
            {
                // API'den tüm kategorileri getir (JWT token olmadığı için boş string)
                var response = await SendApiRequestAsync("api/category", HttpMethod.Get, string.Empty);

                // HTTP response başarısız ise hata döndür
                if (!response.IsSuccessStatusCode)
                {
                    return Result.Error("Kategoriler yüklenirken bir hata oluştu.");
                }

                // Başarılı response'dan JSON içeriğini oku
                var responseContent = await response.Content.ReadAsStringAsync();
                // JSON'ı CategoryDto listesine deserialize et
                var categories = JsonSerializer.Deserialize<List<CategoryDto>>(responseContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true // Büyük/küçük harf duyarsız
                });

                // Deserialize edilen listeyi döndür (null ise boş liste)
                return Result.Success(categories ?? new List<CategoryDto>());
            }
            catch (Exception ex)
            {
                // Beklenmeyen hatalar için exception mesajını döndür
                return Result.Error($"Kategoriler yüklenirken bir hata oluştu: {ex.Message}");
            }
        }

        /// <summary>
        /// Belirtilen ID'ye sahip kategoriyi getirir
        /// </summary>
        /// <param name="id">Kategori ID'si</param>
        /// <returns>Kategori bilgileri</returns>
        public async Task<Result<CategoryDto>> GetCategoryByIdAsync(int id)
        {
            try
            {
                // API'den belirli ID'deki kategoriyi getir
                var response = await SendApiRequestAsync($"api/category/{id}", HttpMethod.Get, string.Empty);

                // HTTP response başarısız ise hata döndür
                if (!response.IsSuccessStatusCode)
                {
                    // 404 hatası - kategori bulunamadı
                    if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                    {
                        return Result.NotFound("Kategori bulunamadı.");
                    }
                    // Diğer hatalar için genel hata mesajı
                    return Result.Error("Kategori yüklenirken bir hata oluştu.");
                }

                // Başarılı response'dan JSON içeriğini oku
                var responseContent = await response.Content.ReadAsStringAsync();
                // JSON'ı CategoryDto nesnesine deserialize et
                var category = JsonSerializer.Deserialize<CategoryDto>(responseContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true // Büyük/küçük harf duyarsız
                });

                // Deserialize edilen nesne geçerli ise başarılı döndür
                if (category != null)
                {
                    return Result.Success(category);
                }

                // Kategori bulunamadıysa hata döndür
                return Result.Error("Kategori bulunamadı.");
            }
            catch (Exception ex)
            {
                // Beklenmeyen hatalar için exception mesajını döndür
                return Result.Error($"Kategori yüklenirken bir hata oluştu: {ex.Message}");
            }
        }

        /// <summary>
        /// Yeni kategori oluşturur
        /// </summary>
        /// <param name="request">Kategori oluşturma bilgileri</param>
        /// <returns>Oluşturulan kategori bilgileri</returns>
        public async Task<Result<CategoryDto>> CreateCategoryAsync(CreateCategoryRequestDto request)
        {
            try
            {
                // API'ye yeni kategori oluşturma isteği gönder
                var response = await SendApiRequestAsync("api/category", HttpMethod.Post, string.Empty, request);

                // HTTP response başarısız ise hata döndür
                if (!response.IsSuccessStatusCode)
                {
                    // Hata mesajını response'dan oku
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return Result.Error($"Kategori oluşturulurken bir hata oluştu: {errorContent}");
                }

                // Başarılı response'dan JSON içeriğini oku
                var responseContent = await response.Content.ReadAsStringAsync();
                // JSON'ı CategoryDto nesnesine deserialize et
                var category = JsonSerializer.Deserialize<CategoryDto>(responseContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true // Büyük/küçük harf duyarsız
                });

                // Deserialize edilen nesne geçerli ise başarılı döndür
                if (category != null)
                {
                    return Result.Success(category);
                }

                // Kategori oluşturuldu ama yanıt alınamadıysa hata döndür
                return Result.Error("Kategori oluşturuldu ancak yanıt alınamadı.");
            }
            catch (Exception ex)
            {
                // Beklenmeyen hatalar için exception mesajını döndür
                return Result.Error($"Kategori oluşturulurken bir hata oluştu: {ex.Message}");
            }
        }

        /// <summary>
        /// Mevcut kategoriyi günceller
        /// </summary>
        /// <param name="id">Güncellenecek kategori ID'si</param>
        /// <param name="request">Güncelleme bilgileri</param>
        /// <returns>Güncelleme işlemi sonucu</returns>
        public async Task<Result<bool>> UpdateCategoryAsync(int id, UpdateCategoryRequestDto request)
        {
            try
            {
                // API'ye kategori güncelleme isteği gönder
                var response = await SendApiRequestAsync($"api/category/{id}", HttpMethod.Put, string.Empty, request);

                // HTTP response başarılı ise true döndür
                if (response.IsSuccessStatusCode)
                {
                    return Result.Success(true);
                }

                // Başarısız response'dan hata mesajını oku
                var errorContent = await response.Content.ReadAsStringAsync();
                return Result.Error($"Kategori güncellenirken bir hata oluştu: {errorContent}");
            }
            catch (Exception ex)
            {
                // Beklenmeyen hatalar için exception mesajını döndür
                return Result.Error($"Kategori güncellenirken bir hata oluştu: {ex.Message}");
            }
        }

        /// <summary>
        /// Kategoriyi siler (soft delete)
        /// </summary>
        /// <param name="id">Silinecek kategori ID'si</param>
        /// <returns>Silme işlemi sonucu</returns>
        public async Task<Result<bool>> DeleteCategoryAsync(int id)
        {
            try
            {
                // API'ye kategori silme isteği gönder
                var response = await SendApiRequestAsync($"api/category/{id}", HttpMethod.Delete, string.Empty);

                // HTTP response başarılı ise true döndür
                if (response.IsSuccessStatusCode)
                {
                    return Result.Success(true);
                }

                // Başarısız response'dan hata mesajını oku
                var errorContent = await response.Content.ReadAsStringAsync();
                return Result.Error($"Kategori silinirken bir hata oluştu: {errorContent}");
            }
            catch (Exception ex)
            {
                // Beklenmeyen hatalar için exception mesajını döndür
                return Result.Error($"Kategori silinirken bir hata oluştu: {ex.Message}");
            }
        }
    }
}
