using App.Data.Entities;

namespace ETicaret.Web.ViewModels
{
    public class DashboardViewModel
    {
        public UserEntity User { get; set; } = null!;
        public int TotalOrders { get; set; }
        public int TotalProducts { get; set; }
    }
}
