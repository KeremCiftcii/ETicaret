using Ardalis.Result;
using App.Models.DTO.Order;

namespace App.Services.Abstract
{
    /// <summary>
    /// Sipariş işlemleri için servis interface'i
    /// </summary>
    public interface IOrderService
    {
        /// <summary>
        /// Yeni sipariş oluşturur
        /// </summary>
        /// <param name="jwt">Kullanıcının JWT token'ı (kimlik doğrulama için)</param>
        /// <param name="newOrderRequest">Sipariş oluşturma bilgileri (ürünler, teslimat adresi)</param>
        /// <returns>Oluşturulan sipariş bilgileri</returns>
        Task<Result<NewOrderResponseDto>> PlaceOrderAsync(string jwt, NewOrderRequestDto newOrderRequest);

        /// <summary>
        /// Kullanıcının siparişlerini getirir
        /// </summary>
        /// <param name="jwt">Kullanıcının JWT token'ı (kimlik doğrulama için)</param>
        /// <returns>Kullanıcının sipariş listesi</returns>
        Task<Result<MyOrdersResponseDto>> GetMyOrdersAsync(string jwt);
    }
}
