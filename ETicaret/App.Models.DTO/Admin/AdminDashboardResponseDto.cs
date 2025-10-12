namespace App.Models.DTO.Admin
{
    public class AdminDashboardResponseDto
    {
        public int TotalUsers { get; set; }
        public int TotalProducts { get; set; }
        public int TotalOrders { get; set; }
        public int TotalCategories { get; set; }
        public int PendingComments { get; set; }
        public int PendingSellerRequests { get; set; }
    }
}
