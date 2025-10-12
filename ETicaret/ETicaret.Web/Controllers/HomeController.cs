using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using App.Data.Interfaces;
using App.Data.Entities;
using ETicaret.Web.ViewModels;

namespace ETicaret.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public HomeController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var context = _unitOfWork.Repository<ProductEntity>().GetContext();
                
                // Ana sayfa için öne çıkan ürünleri getir
                var featuredProducts = await context.Products
                    .Include(p => p.Category)
                    .Include(p => p.Images.Take(1))
                    .Where(p => p.Enabled)
                    .OrderByDescending(p => p.CreatedAt)
                    .Take(8)
                    .ToListAsync();

                // Kategorileri getir
                var categories = await context.Categories
                    .Where(c => c.Products.Any(p => p.Enabled))
                    .Take(6)
                    .ToListAsync();

                var viewModel = new HomeIndexViewModel
                {
                    FeaturedProducts = featuredProducts,
                    Categories = categories
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Ana sayfa yüklenirken bir hata oluştu.";
                return View(new HomeIndexViewModel());
            }
        }

        public IActionResult AboutUs()
        {
            ViewBag.PageTitle = "Hakkımızda";
            ViewBag.PageDescription = "E-Ticaret platformumuz hakkında detaylı bilgi.";
            return View();
        }

        public IActionResult Contact()
        {
            ViewBag.PageTitle = "İletişim";
            ViewBag.PageDescription = "Bizimle iletişime geçin.";
            return View();
        }

        public async Task<IActionResult> Listing(string category = null, string search = null, int page = 1)
        {
            try
            {
                var context = _unitOfWork.Repository<ProductEntity>().GetContext();
                
                var query = context.Products
                    .Include(p => p.Category)
                    .Include(p => p.Images.Take(1))
                    .Where(p => p.Enabled)
                    .AsQueryable();

                if (!string.IsNullOrEmpty(category))
                {
                    query = query.Where(p => p.Category.Name == category);
                }

                if (!string.IsNullOrEmpty(search))
                {
                    query = query.Where(p => p.Name.Contains(search) || p.Details.Contains(search));
                }

                var pageSize = 12;
                var totalProducts = await query.CountAsync();
                var totalPages = (int)Math.Ceiling((double)totalProducts / pageSize);

                var products = await query
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                var viewModel = new ProductListingViewModel
                {
                    Products = products,
                    Categories = await context.Categories.ToListAsync(),
                    CurrentPage = page,
                    TotalPages = totalPages,
                    Category = category,
                    Search = search,
                    TotalProducts = totalProducts
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Ürünler listelenirken bir hata oluştu.";
                return View(new ProductListingViewModel());
            }
        }

        public async Task<IActionResult> ProductDetail(string categoryName, string title, int id)
        {
            try
            {
                var context = _unitOfWork.Repository<ProductEntity>().GetContext();
                
                var product = await context.Products
                    .Include(p => p.Category)
                    .Include(p => p.Images)
                    .Include(p => p.Comments.Where(c => c.IsConfirmed))
                    .ThenInclude(c => c.User)
                    .FirstOrDefaultAsync(p => p.Id == id && p.Enabled);

                if (product == null)
                {
                    return NotFound();
                }

                // İlgili ürünleri getir
                var relatedProducts = await context.Products
                    .Include(p => p.Images.Take(1))
                    .Where(p => p.CategoryId == product.CategoryId && p.Id != product.Id && p.Enabled)
                    .Take(4)
                    .ToListAsync();

                var viewModel = new ProductDetailViewModel
                {
                    Product = product,
                    ApprovedComments = product.Comments.ToList(),
                    RelatedProducts = relatedProducts,
                    NewComment = new ProductCommentViewModel()
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Ürün detayları yüklenirken bir hata oluştu.";
                return RedirectToAction("Listing");
            }
        }

        public IActionResult Error()
        {
            return View();
        }
    }
}
