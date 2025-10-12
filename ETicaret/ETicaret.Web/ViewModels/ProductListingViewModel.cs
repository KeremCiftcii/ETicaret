using App.Data.Entities;

namespace ETicaret.Web.ViewModels
{
    public class ProductListingViewModel
    {
        public List<ProductEntity> Products { get; set; } = new List<ProductEntity>();
        public List<CategoryEntity> Categories { get; set; } = new List<CategoryEntity>();
        public int CurrentPage { get; set; } = 1;
        public int TotalPages { get; set; } = 1;
        public string? Category { get; set; }
        public string? Search { get; set; }
        public int TotalProducts { get; set; } = 0;
    }
}
