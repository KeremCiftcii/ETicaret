using Ardalis.Result;
using App.Models.DTO.Admin;
using App.Services.Abstract;
using System.Net.Http;
using System.Text.Json;

namespace App.Services.Concrete
{
    /// <summary>
    /// Admin paneli işlemlerini yöneten servis sınıfı
    /// </summary>
    public class AdminService : BaseService, IAdminService
    {
        /// <summary>
        /// AdminService constructor'ı - BaseService'e "DataAPI" client adını geçer
        /// </summary>
        /// <param name="httpClientFactory">HTTP client factory instance'ı</param>
        public AdminService(IHttpClientFactory httpClientFactory) : base(httpClientFactory, "DataAPI")
        {
        }

        /// <summary>
        /// Admin dashboard için gerekli istatistikleri getirir
        /// </summary>
        /// <returns>Dashboard istatistikleri (toplam kullanıcı, ürün, sipariş sayıları)</returns>
        public async Task<Result<AdminDashboardResponseDto>> GetDashboardAsync()
        {
            try
            {
                // API'den dashboard istatistiklerini getir (JWT token olmadığı için boş string)
                var response = await SendApiRequestAsync("api/admin/dashboard", HttpMethod.Get, string.Empty);

                // HTTP response başarısız ise hata döndür
                if (!response.IsSuccessStatusCode)
                {
                    return Result.Error("Dashboard bilgileri yüklenirken bir hata oluştu.");
                }

                // Başarılı response'dan JSON içeriğini oku
                var responseContent = await response.Content.ReadAsStringAsync();
                // JSON'ı AdminDashboardResponseDto nesnesine deserialize et
                var dashboard = JsonSerializer.Deserialize<AdminDashboardResponseDto>(responseContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true // Büyük/küçük harf duyarsız
                });

                // Deserialize edilen nesne geçerli ise başarılı döndür
                if (dashboard != null)
                {
                    return Result.Success(dashboard);
                }

                // Dashboard bilgileri alınamadıysa hata döndür
                return Result.Error("Dashboard bilgileri alınamadı.");
            }
            catch (Exception ex)
            {
                // Beklenmeyen hatalar için exception mesajını döndür
                return Result.Error($"Dashboard bilgileri yüklenirken bir hata oluştu: {ex.Message}");
            }
        }
    }
}
