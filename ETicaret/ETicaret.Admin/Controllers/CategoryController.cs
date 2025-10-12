using Microsoft.AspNetCore.Mvc;
using ETicaret.Admin.ViewModels;
using App.Services.Abstract;
using App.Models.DTO.Category;

namespace ETicaret.Admin.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateCategoryViewModel model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var request = new CreateCategoryRequestDto
                    {
                        Name = model.Name,
                        Description = model.Description
                    };

                    var result = await _categoryService.CreateCategoryAsync(request);

                    if (result.IsSuccess)
                    {
                        TempData["SuccessMessage"] = "Kategori başarıyla oluşturuldu.";
                        return RedirectToAction("Index", "Home");
                    }
                    else
                    {
                        ModelState.AddModelError("", result.Errors.FirstOrDefault() ?? "Kategori oluşturulurken bir hata oluştu.");
                    }
                }
                return View(model);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Kategori oluşturulurken bir hata oluştu.");
                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var result = await _categoryService.GetCategoryByIdAsync(id);

                if (result.IsSuccess)
                {
                    var category = result.Value;
                    var viewModel = new EditCategoryViewModel
                    {
                        Id = category.Id,
                        Name = category.Name,
                        Description = category.Description
                    };
                    return View(viewModel);
                }

                if (result.Status == Ardalis.Result.ResultStatus.NotFound)
                {
                    return NotFound();
                }

                ViewBag.ErrorMessage = result.Errors.FirstOrDefault() ?? "Kategori bilgileri yüklenirken bir hata oluştu.";
                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Kategori bilgileri yüklenirken bir hata oluştu.";
                return RedirectToAction("Index", "Home");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditCategoryViewModel model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var request = new UpdateCategoryRequestDto
                    {
                        Name = model.Name,
                        Description = model.Description
                    };

                    var result = await _categoryService.UpdateCategoryAsync(model.Id, request);

                    if (result.IsSuccess)
                    {
                        TempData["SuccessMessage"] = "Kategori başarıyla güncellendi.";
                        return RedirectToAction("Index", "Home");
                    }
                    else
                    {
                        ModelState.AddModelError("", result.Errors.FirstOrDefault() ?? "Kategori güncellenirken bir hata oluştu.");
                    }
                }
                return View(model);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Kategori güncellenirken bir hata oluştu.");
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var result = await _categoryService.DeleteCategoryAsync(id);

                if (result.IsSuccess)
                {
                    TempData["SuccessMessage"] = "Kategori başarıyla silindi.";
                }
                else
                {
                    TempData["ErrorMessage"] = result.Errors.FirstOrDefault() ?? "Kategori silinirken bir hata oluştu.";
                }

                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Kategori silinirken bir hata oluştu.";
                return RedirectToAction("Index", "Home");
            }
        }
    }
}
