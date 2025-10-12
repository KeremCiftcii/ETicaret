using App.Data.Entities;

namespace ETicaret.Web.ViewModels
{
    public class ProductDetailViewModel
    {
        public ProductEntity Product { get; set; } = null!;
        public List<ProductCommentEntity> ApprovedComments { get; set; } = new List<ProductCommentEntity>();
        public List<ProductEntity> RelatedProducts { get; set; } = new List<ProductEntity>();
        public ProductCommentViewModel NewComment { get; set; } = new ProductCommentViewModel();
    }
}
