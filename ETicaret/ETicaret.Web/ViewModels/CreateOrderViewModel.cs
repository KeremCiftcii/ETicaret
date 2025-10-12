using System.ComponentModel.DataAnnotations;
using App.Data.Entities;

namespace ETicaret.Web.ViewModels
{
    public class CreateOrderViewModel
    {
        [Required(ErrorMessage = "Adres alanı zorunludur.")]
        [Display(Name = "Teslimat Adresi")]
        public string ShippingAddress { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şehir alanı zorunludur.")]
        [Display(Name = "Şehir")]
        public string ShippingCity { get; set; } = string.Empty;

        [Required(ErrorMessage = "Posta kodu zorunludur.")]
        [Display(Name = "Posta Kodu")]
        public string ShippingPostalCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Telefon alanı zorunludur.")]
        [Display(Name = "Telefon")]
        public string ShippingPhone { get; set; } = string.Empty;

        public List<CartItemEntity> CartItems { get; set; } = new List<CartItemEntity>();
        public decimal TotalAmount { get; set; }
    }
}
