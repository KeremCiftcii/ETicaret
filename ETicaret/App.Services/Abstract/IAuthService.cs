using Ardalis.Result;
using App.Models.DTO.Auth;

namespace App.Services.Abstract
{
    /// <summary>
    /// Kullanıcı kimlik doğrulama işlemleri için servis interface'i
    /// </summary>
    public interface IAuthService
    {
        /// <summary>
        /// Kullanıcı giriş işlemini gerçekleştirir
        /// </summary>
        /// <param name="loginRequest">Giriş bilgileri (email, şifre)</param>
        /// <returns>Giriş sonucu (JWT token ve kullanıcı bilgileri)</returns>
        Task<Result<LoginResponseDto>> LoginAsync(LoginRequestDto loginRequest);

        /// <summary>
        /// Yeni kullanıcı kaydı işlemini gerçekleştirir
        /// </summary>
        /// <param name="registerRequest">Kayıt bilgileri (email, ad, soyad, şifre)</param>
        /// <returns>Kayıt işlemi sonucu (başarılı/başarısız)</returns>
        Task<Result<bool>> RegisterAsync(RegisterRequestDto registerRequest);
    }
}
