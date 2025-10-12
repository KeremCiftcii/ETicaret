using System.ComponentModel.DataAnnotations;

namespace ETicaret.Web.ViewModels
{
    public class ProductCommentViewModel
    {
        [Required(ErrorMessage = "Yorum alanı zorunludur.")]
        [StringLength(500, MinimumLength = 2, ErrorMessage = "Yorum {2} ile {1} karakter arasında olmalıdır.")]
        [Display(Name = "Yorum")]
        public string Text { get; set; } = string.Empty;

        [Required(ErrorMessage = "Puan seçimi zorunludur.")]
        [Range(1, 5, ErrorMessage = "Puan 1 ile 5 arasında olmalıdır.")]
        [Display(Name = "Puan")]
        public byte StarCount { get; set; } = 5;
    }
}
