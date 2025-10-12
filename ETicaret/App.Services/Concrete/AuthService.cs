using Ardalis.Result;
using App.Models.DTO.Auth;
using App.Services.Abstract;
using System.Net.Http;
using System.Text.Json;

namespace App.Services.Concrete
{
    /// <summary>
    /// Kullanıcı kimlik doğrulama işlemlerini yöneten servis sınıfı
    /// </summary>
    public class AuthService : BaseService, IAuthService
    {
        /// <summary>
        /// AuthService constructor'ı - BaseService'e "DataAPI" client adını geçer
        /// </summary>
        /// <param name="httpClientFactory">HTTP client factory instance'ı</param>
        public AuthService(IHttpClientFactory httpClientFactory) : base(httpClientFactory, "DataAPI")
        {
        }

        /// <summary>
        /// Kullanıcı giriş işlemini gerçekleştirir
        /// </summary>
        /// <param name="loginRequest">Giriş bilgileri (email, şifre)</param>
        /// <returns>Giriş sonucu (JWT token ve kullanıcı bilgileri)</returns>
        public async Task<Result<LoginResponseDto>> LoginAsync(LoginRequestDto loginRequest)
        {
            try
            {
                // API'ye login isteği gönder (JWT token olmadığı için boş string)
                var response = await SendApiRequestAsync("api/auth/login", HttpMethod.Post, string.Empty, loginRequest);

                // HTTP response başarısız ise hata döndür
                if (!response.IsSuccessStatusCode)
                {
                    // 404 hatası - kullanıcı bulunamadı (yanlış email/şifre)
                    if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                    {
                        return Result.NotFound("Email veya şifre hatalı.");
                    }
                    // Diğer hatalar için genel hata mesajı
                    return Result.Error("Giriş sırasında bir hata oluştu.");
                }

                // Başarılı response'dan JSON içeriğini oku
                var responseContent = await response.Content.ReadAsStringAsync();
                // JSON'ı LoginResponseDto nesnesine deserialize et
                var loginResponse = JsonSerializer.Deserialize<LoginResponseDto>(responseContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true // Büyük/küçük harf duyarsız
                });

                // Deserialize edilen nesne geçerli ve token varsa başarılı döndür
                if (loginResponse != null && !string.IsNullOrEmpty(loginResponse.Token))
                {
                    return Result.Success(loginResponse);
                }

                // Token yoksa hata döndür
                return Result.Error("Giriş yanıtı geçersiz.");
            }
            catch (Exception ex)
            {
                // Beklenmeyen hatalar için exception mesajını döndür
                return Result.Error($"Giriş sırasında bir hata oluştu: {ex.Message}");
            }
        }

        /// <summary>
        /// Yeni kullanıcı kaydı işlemini gerçekleştirir
        /// </summary>
        /// <param name="registerRequest">Kayıt bilgileri (email, ad, soyad, şifre)</param>
        /// <returns>Kayıt işlemi sonucu (başarılı/başarısız)</returns>
        public async Task<Result<bool>> RegisterAsync(RegisterRequestDto registerRequest)
        {
            try
            {
                // API'ye kayıt isteği gönder (JWT token olmadığı için boş string)
                var response = await SendApiRequestAsync("api/auth/register", HttpMethod.Post, string.Empty, registerRequest);

                // HTTP response başarılı ise true döndür
                if (response.IsSuccessStatusCode)
                {
                    return Result.Success(true);
                }

                // Başarısız response'dan hata mesajını oku
                var errorContent = await response.Content.ReadAsStringAsync();
                return Result.Error($"Kayıt sırasında bir hata oluştu: {errorContent}");
            }
            catch (Exception ex)
            {
                // Beklenmeyen hatalar için exception mesajını döndür
                return Result.Error($"Kayıt sırasında bir hata oluştu: {ex.Message}");
            }
        }
    }
}
