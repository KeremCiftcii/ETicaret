using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using App.Data.Interfaces;
using App.Data.Entities;
using ETicaret.Web.ViewModels;

namespace ETicaret.Web.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public CartController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
                var context = _unitOfWork.Repository<CartItemEntity>().GetContext();
                var cartItems = await context.CartItems
                    .Include(ci => ci.Product)
                    .ThenInclude(p => p.Category)
                    .Include(ci => ci.Product.Images.Take(1))
                    .Where(ci => ci.UserId == userId)
                    .ToListAsync();

                var viewModel = new CartViewModel
                {
                    Items = cartItems,
                    TotalAmount = cartItems.Sum(ci => ci.Product.Price * ci.Quantity)
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Sepet yüklenirken bir hata oluştu.";
                return View(new CartViewModel());
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddProduct(int productId, byte quantity = 1)
        {
            try
            {
                if (quantity < 1)
                {
                    TempData["ErrorMessage"] = "Geçersiz ürün miktarı.";
                    return RedirectToAction("Index");
                }

                var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
                var context = _unitOfWork.Repository<ProductEntity>().GetContext();
                var product = await context.Products
                    .FirstOrDefaultAsync(p => p.Id == productId && p.Enabled);

                if (product == null)
                {
                    TempData["ErrorMessage"] = "Ürün bulunamadı.";
                    return RedirectToAction("Index");
                }

                if (product.StockAmount < quantity)
                {
                    TempData["ErrorMessage"] = "Yetersiz stok.";
                    return RedirectToAction("Index");
                }

                // Sepette zaten var mı kontrol et
                var existingCartItem = await context.CartItems
                    .FirstOrDefaultAsync(ci => ci.UserId == userId && ci.ProductId == productId);

                if (existingCartItem != null)
                {
                    // Miktarı güncelle
                    existingCartItem.Quantity += quantity;
                    if (existingCartItem.Quantity > product.StockAmount)
                    {
                        existingCartItem.Quantity = product.StockAmount;
                    }
                }
                else
                {
                    // Yeni sepet öğesi ekle
                    var cartItem = new CartItemEntity
                    {
                        UserId = userId,
                        ProductId = productId,
                        Quantity = quantity,
                        CreatedAt = DateTime.UtcNow
                    };

                    await _unitOfWork.Repository<CartItemEntity>().AddAsync(cartItem);
                }

                TempData["SuccessMessage"] = "Ürün sepete eklendi.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Ürün sepete eklenirken bir hata oluştu.";
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int cartItemId, byte quantity)
        {
            try
            {
                if (quantity < 1)
                {
                    TempData["ErrorMessage"] = "Geçersiz ürün miktarı.";
                    return RedirectToAction("Index");
                }

                var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
                var context = _unitOfWork.Repository<CartItemEntity>().GetContext();
                var cartItem = await context.CartItems
                    .Include(ci => ci.Product)
                    .FirstOrDefaultAsync(ci => ci.Id == cartItemId && ci.UserId == userId);

                if (cartItem == null)
                {
                    TempData["ErrorMessage"] = "Sepet öğesi bulunamadı.";
                    return RedirectToAction("Index");
                }

                if (cartItem.Product.StockAmount < quantity)
                {
                    TempData["ErrorMessage"] = "Yetersiz stok.";
                    return RedirectToAction("Index");
                }

                cartItem.Quantity = quantity;
                await _unitOfWork.SaveChangesAsync();

                TempData["SuccessMessage"] = "Sepet güncellendi.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Sepet güncellenirken bir hata oluştu.";
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(int cartItemId)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
                var context = _unitOfWork.Repository<CartItemEntity>().GetContext();
                var cartItem = await context.CartItems
                    .FirstOrDefaultAsync(ci => ci.Id == cartItemId && ci.UserId == userId);

                if (cartItem == null)
                {
                    TempData["ErrorMessage"] = "Sepet öğesi bulunamadı.";
                    return RedirectToAction("Index");
                }

                await _unitOfWork.Repository<CartItemEntity>().RemoveAsync(cartItem);

                TempData["SuccessMessage"] = "Ürün sepetten kaldırıldı.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Ürün sepetten kaldırılırken bir hata oluştu.";
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Clear()
        {
            try
            {
                var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
                var context = _unitOfWork.Repository<CartItemEntity>().GetContext();
                var cartItems = await context.CartItems
                    .Where(ci => ci.UserId == userId)
                    .ToListAsync();

                await _unitOfWork.Repository<CartItemEntity>().RemoveRangeAsync(cartItems);

                TempData["SuccessMessage"] = "Sepet temizlendi.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Sepet temizlenirken bir hata oluştu.";
                return RedirectToAction("Index");
            }
        }
    }
}
