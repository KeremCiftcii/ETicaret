using Ardalis.Result;
using App.Models.DTO.Profile;
using App.Models.DTO.Order;
using App.Models.DTO.Product;
using App.Services.Abstract;
using System.Net.Http;
using System.Text.Json;

namespace App.Services.Concrete
{
    /// <summary>
    /// Kullanıcı profil işlemlerini yöneten servis sınıfı
    /// </summary>
    public class ProfileService : BaseService, IProfileService
    {
        /// <summary>
        /// ProfileService constructor'ı - BaseService'e "DataAPI" client adını geçer
        /// </summary>
        /// <param name="httpClientFactory">HTTP client factory instance'ı</param>
        public ProfileService(IHttpClientFactory httpClientFactory) : base(httpClientFactory, "DataAPI")
        {
        }

        /// <summary>
        /// Kullanıcının profil bilgilerini getirir
        /// </summary>
        /// <param name="jwt">Kullanıcının JWT token'ı (kimlik doğrulama için)</param>
        /// <returns>Kullanıcı profil bilgileri</returns>
        public async Task<Result<ProfileResponseDto>> GetProfileDetailsAsync(string jwt)
        {
            try
            {
                // API'den kullanıcı profil bilgilerini getir (JWT token ile)
                var response = await SendApiRequestAsync("api/profile/details", HttpMethod.Get, jwt);

                // HTTP response başarısız ise hata döndür
                if (!response.IsSuccessStatusCode)
                {
                    // 401 hatası - kullanıcı kimlik doğrulaması başarısız
                    if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    {
                        return Result.Unauthorized(); // Ardalis.Result ile unauthorized döndür
                    }
                    // Diğer hatalar için genel hata mesajı
                    return Result.Error("Profil bilgileri yüklenirken bir hata oluştu.");
                }

                // Başarılı response'dan JSON içeriğini oku
                var responseContent = await response.Content.ReadAsStringAsync();
                // JSON'ı ProfileResponseDto nesnesine deserialize et
                var profile = JsonSerializer.Deserialize<ProfileResponseDto>(responseContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true // Büyük/küçük harf duyarsız
                });

                // Deserialize edilen nesne geçerli ise başarılı döndür
                if (profile != null)
                {
                    return Result.Success(profile);
                }

                // Profil bilgileri alınamadıysa hata döndür
                return Result.Error("Profil bilgileri alınamadı.");
            }
            catch (Exception ex)
            {
                // Beklenmeyen hatalar için exception mesajını döndür
                return Result.Error($"Profil bilgileri yüklenirken bir hata oluştu: {ex.Message}");
            }
        }

        /// <summary>
        /// Kullanıcı profil bilgilerini günceller
        /// </summary>
        /// <param name="jwt">Kullanıcının JWT token'ı (kimlik doğrulama için)</param>
        /// <param name="request">Güncellenecek profil bilgileri</param>
        /// <returns>Güncelleme işlemi sonucu</returns>
        public async Task<Result<bool>> UpdateProfileAsync(string jwt, UpdateProfileRequestDto request)
        {
            try
            {
                // API'ye profil güncelleme isteği gönder (JWT token ile)
                var response = await SendApiRequestAsync("api/profile/edit", HttpMethod.Put, jwt, request);

                // HTTP response başarılı ise true döndür
                if (response.IsSuccessStatusCode)
                {
                    return Result.Success(true);
                }

                // 401 hatası - kullanıcı kimlik doğrulaması başarısız
                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    return Result.Unauthorized(); // Ardalis.Result ile unauthorized döndür
                }

                // Başarısız response'dan hata mesajını oku
                var errorContent = await response.Content.ReadAsStringAsync();
                return Result.Error($"Profil güncellenirken bir hata oluştu: {errorContent}");
            }
            catch (Exception ex)
            {
                // Beklenmeyen hatalar için exception mesajını döndür
                return Result.Error($"Profil güncellenirken bir hata oluştu: {ex.Message}");
            }
        }

        /// <summary>
        /// Kullanıcı şifresini değiştirir
        /// </summary>
        /// <param name="jwt">Kullanıcının JWT token'ı (kimlik doğrulama için)</param>
        /// <param name="request">Şifre değiştirme bilgileri (mevcut şifre, yeni şifre)</param>
        /// <returns>Şifre değiştirme işlemi sonucu</returns>
        public async Task<Result<bool>> ChangePasswordAsync(string jwt, ChangePasswordRequestDto request)
        {
            try
            {
                // API'ye şifre değiştirme isteği gönder (JWT token ile)
                var response = await SendApiRequestAsync("api/profile/change-password", HttpMethod.Post, jwt, request);

                // HTTP response başarılı ise true döndür
                if (response.IsSuccessStatusCode)
                {
                    return Result.Success(true);
                }

                // 401 hatası - kullanıcı kimlik doğrulaması başarısız
                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    return Result.Unauthorized(); // Ardalis.Result ile unauthorized döndür
                }

                // 400 hatası - istek formatı hatalı (örn: mevcut şifre yanlış)
                if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return Result.Error($"Şifre değiştirilemedi: {errorContent}");
                }

                // Diğer hatalar için genel hata mesajı
                return Result.Error("Şifre değiştirilemedi.");
            }
            catch (Exception ex)
            {
                // Beklenmeyen hatalar için exception mesajını döndür
                return Result.Error($"Şifre değiştirilemedi: {ex.Message}");
            }
        }

        /// <summary>
        /// Kullanıcının siparişlerini getirir
        /// </summary>
        /// <param name="jwt">Kullanıcının JWT token'ı (kimlik doğrulama için)</param>
        /// <returns>Kullanıcının sipariş listesi</returns>
        public async Task<Result<MyOrdersResponseDto>> GetMyOrdersAsync(string jwt)
        {
            try
            {
                // API'den kullanıcının siparişlerini getir (JWT token ile)
                var response = await SendApiRequestAsync("api/profile/my-orders", HttpMethod.Get, jwt);

                // HTTP response başarısız ise hata döndür
                if (!response.IsSuccessStatusCode)
                {
                    // 401 hatası - kullanıcı kimlik doğrulaması başarısız
                    if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    {
                        return Result.Unauthorized(); // Ardalis.Result ile unauthorized döndür
                    }
                    // Diğer hatalar için genel hata mesajı
                    return Result.Error("Siparişler yüklenirken bir hata oluştu.");
                }

                // Başarılı response'dan JSON içeriğini oku
                var responseContent = await response.Content.ReadAsStringAsync();
                // JSON'ı MyOrdersResponseDto nesnesine deserialize et
                var orders = JsonSerializer.Deserialize<MyOrdersResponseDto>(responseContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true // Büyük/küçük harf duyarsız
                });

                // Deserialize edilen nesne geçerli ise başarılı döndür
                if (orders != null)
                {
                    return Result.Success(orders);
                }

                // Siparişler yüklenemediyse hata döndür
                return Result.Error("Siparişler yüklenemedi.");
            }
            catch (Exception ex)
            {
                // Beklenmeyen hatalar için exception mesajını döndür
                return Result.Error($"Siparişler yüklenirken bir hata oluştu: {ex.Message}");
            }
        }

        /// <summary>
        /// Satıcının ürünlerini getirir (sadece Seller rolündeki kullanıcılar için)
        /// </summary>
        /// <param name="jwt">Kullanıcının JWT token'ı (kimlik doğrulama için)</param>
        /// <returns>Satıcının ürün listesi</returns>
        public async Task<Result<MyProductsResponseDto>> GetMyProductsAsync(string jwt)
        {
            try
            {
                // API'den kullanıcının ürünlerini getir (JWT token ile)
                var response = await SendApiRequestAsync("api/profile/my-products", HttpMethod.Get, jwt);

                // HTTP response başarısız ise hata döndür
                if (!response.IsSuccessStatusCode)
                {
                    // 401 hatası - kullanıcı kimlik doğrulaması başarısız
                    if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    {
                        return Result.Unauthorized(); // Ardalis.Result ile unauthorized döndür
                    }
                    // 403 hatası - yetki yok (sadece satıcılar ürün ekleyebilir)
                    if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
                    {
                        return Result.Forbidden("Bu işlem sadece satıcılar için geçerlidir.");
                    }
                    // Diğer hatalar için genel hata mesajı
                    return Result.Error("Ürünler yüklenirken bir hata oluştu.");
                }

                // Başarılı response'dan JSON içeriğini oku
                var responseContent = await response.Content.ReadAsStringAsync();
                // JSON'ı MyProductsResponseDto nesnesine deserialize et
                var products = JsonSerializer.Deserialize<MyProductsResponseDto>(responseContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true // Büyük/küçük harf duyarsız
                });

                // Deserialize edilen nesne geçerli ise başarılı döndür
                if (products != null)
                {
                    return Result.Success(products);
                }

                // Ürünler yüklenemediyse hata döndür
                return Result.Error("Ürünler yüklenemedi.");
            }
            catch (Exception ex)
            {
                // Beklenmeyen hatalar için exception mesajını döndür
                return Result.Error($"Ürünler yüklenirken bir hata oluştu: {ex.Message}");
            }
        }
    }
}
