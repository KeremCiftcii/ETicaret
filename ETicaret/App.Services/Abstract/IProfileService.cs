using Ardalis.Result;
using App.Models.DTO.Profile;
using App.Models.DTO.Order;
using App.Models.DTO.Product;

namespace App.Services.Abstract
{
    /// <summary>
    /// Kullanıcı profil işlemleri için servis interface'i
    /// </summary>
    public interface IProfileService
    {
        /// <summary>
        /// Kullanıcının profil bilgilerini getirir
        /// </summary>
        /// <param name="jwt">Kullanıcının JWT token'ı (kimlik doğrulama için)</param>
        /// <returns>Kullanıcı profil bilgileri</returns>
        Task<Result<ProfileResponseDto>> GetProfileDetailsAsync(string jwt);

        /// <summary>
        /// Kullanıcı profil bilgilerini günceller
        /// </summary>
        /// <param name="jwt">Kullanıcının JWT token'ı (kimlik doğrulama için)</param>
        /// <param name="request">Güncellenecek profil bilgileri</param>
        /// <returns>Güncelleme işlemi sonucu</returns>
        Task<Result<bool>> UpdateProfileAsync(string jwt, UpdateProfileRequestDto request);

        /// <summary>
        /// Kullanıcı şifresini değiştirir
        /// </summary>
        /// <param name="jwt">Kullanıcının JWT token'ı (kimlik doğrulama için)</param>
        /// <param name="request">Şifre değiştirme bilgileri (mevcut şifre, yeni şifre)</param>
        /// <returns>Şifre değiştirme işlemi sonucu</returns>
        Task<Result<bool>> ChangePasswordAsync(string jwt, ChangePasswordRequestDto request);

        /// <summary>
        /// Kullanıcının siparişlerini getirir
        /// </summary>
        /// <param name="jwt">Kullanıcının JWT token'ı (kimlik doğrulama için)</param>
        /// <returns>Kullanıcının sipariş listesi</returns>
        Task<Result<MyOrdersResponseDto>> GetMyOrdersAsync(string jwt);

        /// <summary>
        /// Satıcının ürünlerini getirir (sadece Seller rolündeki kullanıcılar için)
        /// </summary>
        /// <param name="jwt">Kullanıcının JWT token'ı (kimlik doğrulama için)</param>
        /// <returns>Satıcının ürün listesi</returns>
        Task<Result<MyProductsResponseDto>> GetMyProductsAsync(string jwt);
    }
}
