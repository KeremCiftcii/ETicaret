using App.Data.Entities;

namespace ETicaret.Web.ViewModels
{
    public class HomeIndexViewModel
    {
        public List<ProductEntity> FeaturedProducts { get; set; } = new List<ProductEntity>();
        public List<CategoryEntity> Categories { get; set; } = new List<CategoryEntity>();
    }
}
