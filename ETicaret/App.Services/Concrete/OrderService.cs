using Ardalis.Result;
using App.Models.DTO.Order;
using App.Services.Abstract;
using System.Net.Http;
using System.Text.Json;

namespace App.Services.Concrete
{
    /// <summary>
    /// Sipariş işlemlerini yöneten servis sınıfı
    /// </summary>
    public class OrderService : BaseService, IOrderService
    {
        /// <summary>
        /// OrderService constructor'ı - BaseService'e "DataAPI" client adını geçer
        /// </summary>
        /// <param name="httpClientFactory">HTTP client factory instance'ı</param>
        public OrderService(IHttpClientFactory httpClientFactory) : base(httpClientFactory, "DataAPI")
        {
        }

        /// <summary>
        /// Yeni sipariş oluşturur
        /// </summary>
        /// <param name="jwt">Kullanıcının JWT token'ı (kimlik doğrulama için)</param>
        /// <param name="newOrderRequest">Sipariş oluşturma bilgileri (ürünler, teslimat adresi)</param>
        /// <returns>Oluşturulan sipariş bilgileri</returns>
        public async Task<Result<NewOrderResponseDto>> PlaceOrderAsync(string jwt, NewOrderRequestDto newOrderRequest)
        {
            try
            {
                // API'ye yeni sipariş oluşturma isteği gönder (JWT token ile)
                var response = await SendApiRequestAsync("api/order", HttpMethod.Post, jwt, newOrderRequest);

                // HTTP response başarısız ise hata döndür
                if (!response.IsSuccessStatusCode)
                {
                    // 401 hatası - kullanıcı kimlik doğrulaması başarısız
                    if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    {
                        return Result.Unauthorized(); // Ardalis.Result ile unauthorized döndür
                    }
                    // 400 hatası - istek formatı hatalı
                    if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                    {
                        var errorContent = await response.Content.ReadAsStringAsync();
                        return Result.Error($"Sipariş oluşturulurken bir hata oluştu: {errorContent}");
                    }
                    // Diğer hatalar için genel hata mesajı
                    return Result.Error("Sipariş oluşturulurken bir hata oluştu.");
                }

                // Başarılı response'dan JSON içeriğini oku
                var responseContent = await response.Content.ReadAsStringAsync();
                // JSON'ı NewOrderResponseDto nesnesine deserialize et
                var newOrderResponse = JsonSerializer.Deserialize<NewOrderResponseDto>(responseContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true // Büyük/küçük harf duyarsız
                });

                // Deserialize edilen nesne geçerli ise başarılı döndür
                if (newOrderResponse != null)
                {
                    return Result.Success(newOrderResponse);
                }

                // Sipariş oluşturuldu ama yanıt alınamadıysa hata döndür
                return Result.Error("Sipariş oluşturuldu ancak yanıt alınamadı.");
            }
            catch (Exception ex)
            {
                // Beklenmeyen hatalar için exception mesajını döndür
                return Result.Error($"Sipariş oluşturulurken bir hata oluştu: {ex.Message}");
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
    }
}
