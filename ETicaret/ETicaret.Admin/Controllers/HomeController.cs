using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ETicaret.Admin.ViewModels;
using App.Services.Abstract;

namespace ETicaret.Admin.Controllers
{
    [Authorize(Roles = "Admin")]
    public class HomeController : Controller
    {
        private readonly IAdminService _adminService;

        public HomeController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var result = await _adminService.GetDashboardAsync();
                
                if (result.IsSuccess)
                {
                    var dashboardData = result.Value;
                    var viewModel = new AdminDashboardViewModel
                    {
                        TotalUsers = dashboardData.TotalUsers,
                        TotalProducts = dashboardData.TotalProducts,
                        TotalOrders = dashboardData.TotalOrders,
                        TotalCategories = dashboardData.TotalCategories,
                        PendingComments = dashboardData.PendingComments,
                        PendingSellerRequests = dashboardData.PendingSellerRequests
                    };
                    return View(viewModel);
                }

                ViewBag.ErrorMessage = result.Errors.FirstOrDefault() ?? "Dashboard bilgileri yüklenirken bir hata oluştu.";
                return View(new AdminDashboardViewModel());
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Dashboard bilgileri yüklenirken bir hata oluştu.";
                return View(new AdminDashboardViewModel());
            }
        }

        public IActionResult Error()
        {
            return View();
        }
    }
}
