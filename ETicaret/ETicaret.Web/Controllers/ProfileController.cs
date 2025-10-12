using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using App.Data.Interfaces;
using App.Data.Entities;
using ETicaret.Web.ViewModels;

namespace ETicaret.Web.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProfileController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IActionResult> Details()
        {
            try
            {
                var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
                var context = _unitOfWork.Repository<UserEntity>().GetContext();
                var user = await context.Users
                    .Include(u => u.Role)
                    .FirstOrDefaultAsync(u => u.Id == userId);

                if (user == null)
                {
                    return NotFound();
                }

                var viewModel = new DashboardViewModel
                {
                    User = user,
                    TotalOrders = await context.Orders.CountAsync(o => o.UserId == userId),
                    TotalProducts = await context.Products.CountAsync(p => p.SellerId == userId && p.Enabled)
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Profil bilgileri yüklenirken bir hata oluştu.";
                return View(new DashboardViewModel());
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit()
        {
            try
            {
                var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
                var context = _unitOfWork.Repository<UserEntity>().GetContext();
                var user = await context.Users.FirstOrDefaultAsync(u => u.Id == userId);

                if (user == null)
                {
                    return NotFound();
                }

                var viewModel = new EditProfileViewModel
                {
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Email = user.Email
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Profil bilgileri yüklenirken bir hata oluştu.";
                return RedirectToAction("Details");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditProfileViewModel model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
                    var userContext = _unitOfWork.Repository<UserEntity>().GetContext();
                    var user = await userContext.Users.FirstOrDefaultAsync(u => u.Id == userId);

                    if (user == null)
                    {
                        return NotFound();
                    }

                    // Email değişikliği varsa kontrol et
                    if (user.Email != model.Email)
                    {
                        var existingUser = await userContext.Users
                            .FirstOrDefaultAsync(u => u.Email == model.Email && u.Id != userId);

                        if (existingUser != null)
                        {
                            ModelState.AddModelError("Email", "Bu email adresi zaten kullanılıyor.");
                            return View(model);
                        }
                    }

                    user.FirstName = model.FirstName;
                    user.LastName = model.LastName;
                    user.Email = model.Email;

                    await _unitOfWork.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Profil bilgileri başarıyla güncellendi.";
                    return RedirectToAction("Details");
                }

                return View(model);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Profil güncellenirken bir hata oluştu. Lütfen tekrar deneyin.");
                return View(model);
            }
        }

        public async Task<IActionResult> MyOrders()
        {
            try
            {
                var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
                var context = _unitOfWork.Repository<OrderEntity>().GetContext();
                var orders = await context.Orders
                    .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                    .Where(o => o.UserId == userId)
                    .OrderByDescending(o => o.CreatedAt)
                    .ToListAsync();

                return View(orders);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Siparişler yüklenirken bir hata oluştu.";
                return View(new List<OrderEntity>());
            }
        }

        public async Task<IActionResult> MyProducts()
        {
            try
            {
                var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
                var context = _unitOfWork.Repository<ProductEntity>().GetContext();
                var products = await context.Products
                    .Include(p => p.Category)
                    .Include(p => p.Images.Take(1))
                    .Where(p => p.SellerId == userId && p.Enabled)
                    .OrderByDescending(p => p.CreatedAt)
                    .ToListAsync();

                return View(products);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Ürünler yüklenirken bir hata oluştu.";
                return View(new List<ProductEntity>());
            }
        }
    }
}
