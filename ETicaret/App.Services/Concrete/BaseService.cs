using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;

namespace App.Services.Concrete
{
    /// <summary>
    /// Tüm servis sınıfları için temel HTTP istek yapma fonksiyonalitesini sağlayan abstract sınıf
    /// </summary>
    public abstract class BaseService
    {
        // HTTP istekleri için kullanılacak HttpClient instance'ı
        protected readonly HttpClient _client;

        /// <summary>
        /// BaseService constructor'ı - HttpClientFactory'dan belirtilen isimdeki client'ı alır
        /// </summary>
        /// <param name="httpClientFactory">HTTP client factory instance'ı</param>
        /// <param name="clientName">Kullanılacak HTTP client'ın adı (örn: "DataAPI")</param>
        protected BaseService(IHttpClientFactory httpClientFactory, string clientName)
        {
            _client = httpClientFactory.CreateClient(clientName);
        }

        /// <summary>
        /// API endpoint'lerine HTTP istek gönderen yardımcı metot
        /// </summary>
        /// <param name="apiRoute">API endpoint yolu (örn: "api/auth/login")</param>
        /// <param name="method">HTTP metodu (GET, POST, PUT, DELETE)</param>
        /// <param name="jwt">JWT token (Authorization header için)</param>
        /// <param name="payload">İstek gövdesinde gönderilecek veri (POST/PUT için)</param>
        /// <returns>HTTP response mesajı</returns>
        protected async Task<HttpResponseMessage> SendApiRequestAsync(string apiRoute, HttpMethod method, string jwt, object? payload = null)
        {
            // Yeni HTTP istek mesajı oluştur
            var httpRequestMessage = new HttpRequestMessage(method, apiRoute);

            // JWT token varsa Authorization header'ına ekle
            if (!string.IsNullOrEmpty(jwt))
            {
                httpRequestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", jwt);
            }

            // Payload varsa JSON formatında request body'ye ekle
            if (payload != null)
            {
                var json = JsonSerializer.Serialize(payload);
                httpRequestMessage.Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
            }

            // HTTP isteğini gönder ve response'u döndür
            return await _client.SendAsync(httpRequestMessage);
        }
    }
}
