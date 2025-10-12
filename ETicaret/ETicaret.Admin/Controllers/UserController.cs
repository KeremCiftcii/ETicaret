using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using App.Data;
using App.Data.Entities;

namespace ETicaret.Admin.Controllers
{
    public class UserController : Controller
    {
        private readonly AppDbContext _context;

        public UserController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> List()
        {
            try
            {
                var users = await _context.Users
                    .Include(u => u.Role)
                    .OrderBy(u => u.CreatedAt)
                    .ToListAsync();

                return View(users);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Kullanıcılar yüklenirken bir hata oluştu.";
                return View(new List<UserEntity>());
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id)
        {
            try
            {
                var user = await _context.Users
                    .Include(u => u.Role)
                    .FirstOrDefaultAsync(u => u.Id == id);

                if (user == null)
                {
                    return NotFound();
                }

                if (user.Role.Name == "Buyer")
                {
                    // Buyer'ı Seller yap
                    user.RoleId = 2; // Seller rolü
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = $"{user.FirstName} {user.LastName} satıcı olarak onaylandı.";
                }
                else
                {
                    TempData["ErrorMessage"] = "Bu kullanıcı zaten satıcı.";
                }

                return RedirectToAction("List");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Onay işlemi sırasında bir hata oluştu.";
                return RedirectToAction("List");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            try
            {
                var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == id);

                if (user == null)
                {
                    return NotFound();
                }

                user.Enabled = !user.Enabled;
                await _context.SaveChangesAsync();

                var status = user.Enabled ? "aktif" : "pasif";
                TempData["SuccessMessage"] = $"{user.FirstName} {user.LastName} {status} yapıldı.";

                return RedirectToAction("List");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Durum değiştirilirken bir hata oluştu.";
                return RedirectToAction("List");
            }
        }
    }
}
