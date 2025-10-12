using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using App.Data.Interfaces;
using App.Data.Entities;
using ETicaret.Web.ViewModels;

namespace ETicaret.Web.Controllers
{
    [Authorize]
    public class OrderController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public OrderController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            try
            {
                var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
                var context = _unitOfWork.Repository<CartItemEntity>().GetContext();
                var cartItems = await context.CartItems
                    .Include(ci => ci.Product)
                    .Where(ci => ci.UserId == userId)
                    .ToListAsync();

                if (!cartItems.Any())
                {
                    TempData["ErrorMessage"] = "Sepetiniz boş.";
                    return RedirectToAction("Index", "Cart");
                }

                var viewModel = new CreateOrderViewModel
                {
                    CartItems = cartItems,
                    TotalAmount = cartItems.Sum(ci => ci.Product.Price * ci.Quantity)
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Sipariş sayfası yüklenirken bir hata oluştu.";
                return RedirectToAction("Index", "Cart");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateOrderViewModel model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
                    var cartContext = _unitOfWork.Repository<CartItemEntity>().GetContext();
                    var cartItems = await cartContext.CartItems
                        .Include(ci => ci.Product)
                        .Where(ci => ci.UserId == userId)
                        .ToListAsync();

                    if (!cartItems.Any())
                    {
                        TempData["ErrorMessage"] = "Sepetiniz boş.";
                        return RedirectToAction("Index", "Cart");
                    }

                    // Stok kontrolü
                    foreach (var cartItem in cartItems)
                    {
                        if (cartItem.Product.StockAmount < cartItem.Quantity)
                        {
                            TempData["ErrorMessage"] = $"{cartItem.Product.Name} ürününde yetersiz stok.";
                            return RedirectToAction("Index", "Cart");
                        }
                    }

                    // Sipariş oluştur
                    var order = new OrderEntity
                    {
                        UserId = userId,
                        OrderCode = GenerateOrderCode(),
                        Address = model.ShippingAddress,
                        CreatedAt = DateTime.UtcNow
                    };

                    await _unitOfWork.Repository<OrderEntity>().AddAsync(order);

                    // Sipariş öğelerini oluştur
                    var orderItems = new List<OrderItemEntity>();
                    foreach (var cartItem in cartItems)
                    {
                        var orderItem = new OrderItemEntity
                        {
                            OrderId = order.Id,
                            ProductId = cartItem.ProductId,
                            Quantity = cartItem.Quantity,
                            UnitPrice = cartItem.Product.Price,
                            CreatedAt = DateTime.UtcNow
                        };

                        orderItems.Add(orderItem);

                        // Stok güncelle
                        cartItem.Product.StockAmount -= cartItem.Quantity;
                    }

                    await _unitOfWork.Repository<OrderItemEntity>().AddRangeAsync(orderItems);

                    // Sepeti temizle
                    await _unitOfWork.Repository<CartItemEntity>().RemoveRangeAsync(cartItems);

                    TempData["SuccessMessage"] = $"Siparişiniz başarıyla oluşturuldu. Sipariş kodu: {order.OrderCode}";
                    return RedirectToAction("Details", new { id = order.Id });
                }

                return View(model);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Sipariş oluşturulurken bir hata oluştu. Lütfen tekrar deneyin.");
                return View(model);
            }
        }

        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
                var context = _unitOfWork.Repository<OrderEntity>().GetContext();
                var order = await context.Orders
                    .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                    .ThenInclude(p => p.Category)
                    .FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);

                if (order == null)
                {
                    return NotFound();
                }

                return View(order);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Sipariş detayları yüklenirken bir hata oluştu.";
                return RedirectToAction("MyOrders", "Profile");
            }
        }

        private string GenerateOrderCode()
        {
            return $"ORD-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";
        }
    }
}
