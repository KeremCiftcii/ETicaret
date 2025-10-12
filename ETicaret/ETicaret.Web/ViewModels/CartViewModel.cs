using App.Data.Entities;

namespace ETicaret.Web.ViewModels
{
    public class CartViewModel
    {
        public List<CartItemEntity> Items { get; set; } = new List<CartItemEntity>();
        public decimal TotalAmount { get; set; }
    }
}
