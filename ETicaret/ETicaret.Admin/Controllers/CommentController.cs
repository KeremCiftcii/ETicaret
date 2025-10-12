using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using App.Data;
using App.Data.Entities;

namespace ETicaret.Admin.Controllers
{
    public class CommentController : Controller
    {
        private readonly AppDbContext _context;

        public CommentController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> List()
        {
            try
            {
                var comments = await _context.ProductComments
                    .Include(c => c.Product)
                    .Include(c => c.User)
                    .OrderByDescending(c => c.CreatedAt)
                    .ToListAsync();

                return View(comments);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Yorumlar yüklenirken bir hata oluştu.";
                return View(new List<ProductCommentEntity>());
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id)
        {
            try
            {
                var comment = await _context.ProductComments
                    .Include(c => c.Product)
                    .FirstOrDefaultAsync(c => c.Id == id);

                if (comment == null)
                {
                    return NotFound();
                }

                comment.IsConfirmed = true;
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"'{comment.Product.Name}' ürünündeki yorum onaylandı.";

                return RedirectToAction("List");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Yorum onaylanırken bir hata oluştu.";
                return RedirectToAction("List");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int id)
        {
            try
            {
                var comment = await _context.ProductComments
                    .Include(c => c.Product)
                    .FirstOrDefaultAsync(c => c.Id == id);

                if (comment == null)
                {
                    return NotFound();
                }

                _context.ProductComments.Remove(comment);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"'{comment.Product.Name}' ürünündeki yorum reddedildi ve silindi.";

                return RedirectToAction("List");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Yorum reddedilirken bir hata oluştu.";
                return RedirectToAction("List");
            }
        }
    }
}
