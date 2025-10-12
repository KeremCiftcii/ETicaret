using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using App.Data;
using App.Data.Entities;

namespace ETicaret.Admin.Controllers
{
    public class ProductController : Controller
    {
        private readonly AppDbContext _context;

        public ProductController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var product = await _context.Products
                    .Include(p => p.OrderItems)
                    .FirstOrDefaultAsync(p => p.Id == id && p.Enabled);

                if (product == null)
                {
                    return NotFound();
                }

                // Ürüne ait sipariş var mı kontrol et
                var hasOrders = product.OrderItems.Any();

                if (hasOrders)
                {
                    TempData["ErrorMessage"] = "Bu ürüne ait siparişler bulunduğu için silinemez.";
                    return RedirectToAction("Index", "Home");
                }

                // Ürünü pasif yap (soft delete)
                product.Enabled = false;
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Ürün başarıyla silindi.";
                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Ürün silinirken bir hata oluştu. Lütfen tekrar deneyin.";
                return RedirectToAction("Index", "Home");
            }
        }
    }
}
