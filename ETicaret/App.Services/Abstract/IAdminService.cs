using Ardalis.Result;
using App.Models.DTO.Admin;

namespace App.Services.Abstract
{
    /// <summary>
    /// Admin paneli işlemleri için servis interface'i
    /// </summary>
    public interface IAdminService
    {
        /// <summary>
        /// Admin dashboard için gerekli istatistikleri getirir
        /// </summary>
        /// <returns>Dashboard istatistikleri (toplam kullanıcı, ürün, sipariş sayıları)</returns>
        Task<Result<AdminDashboardResponseDto>> GetDashboardAsync();
    }
}
