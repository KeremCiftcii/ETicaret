using System.ComponentModel.DataAnnotations;

namespace ETicaret.Admin.ViewModels
{
    public class CreateCategoryViewModel
    {
        [Required(ErrorMessage = "Kategori adı zorunludur.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Kategori adı {2} ile {1} karakter arasında olmalıdır.")]
        [Display(Name = "Kategori Adı")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Açıklama {1} karakterden uzun olamaz.")]
        [Display(Name = "Açıklama")]
        public string? Description { get; set; }
    }
}
