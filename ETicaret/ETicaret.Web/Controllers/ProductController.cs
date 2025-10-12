using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using App.Data.Interfaces;
using App.Data.Entities;
using ETicaret.Web.ViewModels;

namespace ETicaret.Web.Controllers
{
    [Authorize]
    public class ProductController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProductController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            try
            {
                                                 var categoryContext = _unitOfWork.Repository<CategoryEntity>().GetContext();
                var categories = await categoryContext.Categories
                    .Where(c => c.Products.Any(p => p.Enabled))
                    .ToListAsync();

                var viewModel = new CreateProductViewModel
                {
                    Categories = categories
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Kategori bilgileri yüklenirken bir hata oluştu.";
                return View(new CreateProductViewModel());
            }
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateProductViewModel model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");

                    var product = new ProductEntity
                    {
                        Name = model.Title,
                        Details = model.Description,
                        Price = model.Price,
                        StockAmount = (byte)model.Stock,
                        CategoryId = model.CategoryId,
                        SellerId = userId,
                        Enabled = true,
                        CreatedAt = DateTime.UtcNow
                    };

                                         await _unitOfWork.Repository<ProductEntity>().AddAsync(product);

                    TempData["SuccessMessage"] = "Ürün başarıyla oluşturuldu.";
                    return RedirectToAction("MyProducts", "Profile");
                }

                // Validation hatası varsa kategorileri tekrar yükle
                var categoryContext = _unitOfWork.Repository<CategoryEntity>().GetContext();
                model.Categories = await categoryContext.Categories.ToListAsync();
                return View(model);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Ürün oluşturulurken bir hata oluştu. Lütfen tekrar deneyin.");
                var categoryContext = _unitOfWork.Repository<CategoryEntity>().GetContext();
                model.Categories = await categoryContext.Categories.ToListAsync();
                return View(model);
            }
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
                var productContext = _unitOfWork.Repository<ProductEntity>().GetContext();
                var product = await productContext.Products
                    .Include(p => p.Category)
                    .FirstOrDefaultAsync(p => p.Id == id && p.SellerId == userId && p.Enabled);

                if (product == null)
                {
                    return NotFound();
                }

                var categories = await productContext.Categories.ToListAsync();

                var viewModel = new EditProductViewModel
                {
                    Id = product.Id,
                    Title = product.Name,
                    Description = product.Details,
                    Price = product.Price,
                    Stock = product.StockAmount,
                    CategoryId = product.CategoryId,
                    Categories = categories
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Ürün bilgileri yüklenirken bir hata oluştu.";
                return RedirectToAction("MyProducts", "Profile");
            }
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditProductViewModel model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
                    var productContext = _unitOfWork.Repository<ProductEntity>().GetContext();
                    var product = await productContext.Products
                        .FirstOrDefaultAsync(p => p.Id == model.Id && p.SellerId == userId && p.Enabled);

                    if (product == null)
                    {
                        return NotFound();
                    }

                    product.Name = model.Title;
                    product.Details = model.Description;
                    product.Price = model.Price;
                    product.StockAmount = (byte)model.Stock;
                    product.CategoryId = model.CategoryId;

                    await _unitOfWork.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Ürün başarıyla güncellendi.";
                    return RedirectToAction("MyProducts", "Profile");
                }

                // Validation hatası varsa kategorileri tekrar yükle
                var categoryContext = _unitOfWork.Repository<CategoryEntity>().GetContext();
                model.Categories = await categoryContext.Categories.ToListAsync();
                return View(model);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Ürün güncellenirken bir hata oluştu. Lütfen tekrar deneyin.");
                var categoryContext = _unitOfWork.Repository<CategoryEntity>().GetContext();
                model.Categories = await categoryContext.Categories.ToListAsync();
                return View(model);
            }
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
                var productContext = _unitOfWork.Repository<ProductEntity>().GetContext();
                var product = await productContext.Products
                    .FirstOrDefaultAsync(p => p.Id == id && p.SellerId == userId && p.Enabled);

                if (product == null)
                {
                    return NotFound();
                }

                // Ürünü pasif yap (soft delete)
                product.Enabled = false;
                await _unitOfWork.SaveChangesAsync();

                TempData["SuccessMessage"] = "Ürün başarıyla silindi.";
                return RedirectToAction("MyProducts", "Profile");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Ürün silinirken bir hata oluştu. Lütfen tekrar deneyin.";
                return RedirectToAction("MyProducts", "Profile");
            }
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Comment(int productId, ProductCommentViewModel model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");

                    // Kullanıcının bu ürünü satın alıp almadığını kontrol et
                    var orderContext = _unitOfWork.Repository<OrderItemEntity>().GetContext();
                    var hasOrdered = await orderContext.OrderItems
                        .AnyAsync(oi => oi.ProductId == productId && oi.Order.UserId == userId);

                    if (!hasOrdered)
                    {
                        TempData["ErrorMessage"] = "Sadece satın aldığınız ürünlere yorum yapabilirsiniz.";
                        return RedirectToAction("ProductDetail", "Home", new { id = productId });
                    }

                    var productComment = new ProductCommentEntity
                    {
                        ProductId = productId,
                        UserId = userId,
                        Text = model.Text,
                        StarCount = model.StarCount,
                        IsConfirmed = false, // Admin onayı gerekli
                        CreatedAt = DateTime.UtcNow
                    };

                    await _unitOfWork.Repository<ProductCommentEntity>().AddAsync(productComment);

                    TempData["SuccessMessage"] = "Yorumunuz başarıyla eklendi ve onay için gönderildi.";
                    return RedirectToAction("ProductDetail", "Home", new { id = productId });
                }

                TempData["ErrorMessage"] = "Yorum bilgileri geçersiz. Lütfen tekrar deneyin.";
                return RedirectToAction("ProductDetail", "Home", new { id = productId });
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Yorum eklenirken bir hata oluştu. Lütfen tekrar deneyin.";
                return RedirectToAction("ProductDetail", "Home", new { id = productId });
            }
        }
    }
}
