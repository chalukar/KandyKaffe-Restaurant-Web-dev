using KandyKaffeWeb_.Models;
using KandyKaffeWeb_.Service;
using KandyKaffeWeb_.Service.IService;
using KandyKaffeWeb_.Service.IService;
using KandyKaffeWeb_Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace KandyKaffeWeb_.Controllers
{
    public class SubCategoryController : Controller
    {
        private readonly ISubCategoryService _subCategoryService;
        private readonly ICategoryService _categoryService;
        public SubCategoryController(ISubCategoryService subCategoryService, ICategoryService categoryService)
        {
            _subCategoryService = subCategoryService;
            _categoryService = categoryService;
        }
        // GET: /SubCategory/
        public async Task<IActionResult> Index()
        {
            var response = await _subCategoryService.GetAllSubCategoryAsync();
            var subCategories = new List<SubCategoryDto>();

            if (response != null && response.IsSuccess && response.Result != null)
            {
                subCategories = JsonConvert.DeserializeObject<List<SubCategoryDto>>(response.Result.ToString()!);
            }

            return View(subCategories);
        }

        // GET: /SubCategory/Create
        public async Task<IActionResult> Create()
        {
            // Fetch categories for dropdown
            var categoryResponse = await _categoryService.GetAllCategoryAsync();
            var categoryList = new List<CategoryDto>();

            if (categoryResponse != null && categoryResponse.IsSuccess && categoryResponse.Result != null)
            {
                categoryList = JsonConvert.DeserializeObject<List<CategoryDto>>(categoryResponse.Result.ToString()!);
            }

            ViewBag.Categories = categoryList;
            return View();
        }

        // POST: /SubCategory/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SubCategoryDto subCategoryDto)
        {
            // Reload categories for dropdown in case of validation errors
            var categoryResponse = await _categoryService.GetAllCategoryAsync();
            var categoryList = new List<CategoryDto>();

            if (categoryResponse != null && categoryResponse.IsSuccess && categoryResponse.Result != null)
            {
                categoryList = JsonConvert.DeserializeObject<List<CategoryDto>>(categoryResponse.Result.ToString()!);
            }

            ViewBag.Categories = categoryList;

            if (!ModelState.IsValid)
            {
                TempData["error"] = "Invalid form submission.";
                return View(subCategoryDto);
            }

            var response = await _subCategoryService.CreateSubCategoryAsync(subCategoryDto);

            if (response != null && response.IsSuccess)
            {
                TempData["success"] = "Subcategory created successfully!";
                return RedirectToAction(nameof(Index));
            }

            TempData["error"] = response?.Message ?? "Error creating subcategory.";
            return View(subCategoryDto);
        }

        // GET: /SubCategory/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var response = await _subCategoryService.GetSubCategoryByIdAsync(id);
            if (response == null || !response.IsSuccess || response.Result == null)
            {
                TempData["error"] = "Subcategory not found.";
                return RedirectToAction(nameof(Index));
            }

            var subCategory = JsonConvert.DeserializeObject<SubCategoryDto>(response.Result.ToString()!);

            // Load categories for dropdown
            var catResponse = await _categoryService.GetAllCategoryAsync();
            var categoryList = new List<CategoryDto>();

            if (catResponse != null && catResponse.IsSuccess && catResponse.Result != null)
            {
                categoryList = JsonConvert.DeserializeObject<List<CategoryDto>>(catResponse.Result.ToString()!);
            }

            ViewBag.Categories = categoryList;
            return View(subCategory);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(SubCategoryDto subCategoryDto)
        {
            // Reload categories for dropdown in case of errors
            var catResponse = await _categoryService.GetAllCategoryAsync();
            var categoryList = new List<CategoryDto>();

            if (catResponse != null && catResponse.IsSuccess && catResponse.Result != null)
            {
                categoryList = JsonConvert.DeserializeObject<List<CategoryDto>>(catResponse.Result.ToString()!);
            }

            ViewBag.Categories = categoryList;

            var response = await _subCategoryService.UpdateSubCategoryAsync(subCategoryDto);

            if (response != null && response.IsSuccess)
            {
                TempData["success"] = "Subcategory updated successfully!";
                return RedirectToAction(nameof(Index));
            }

            TempData["error"] = response?.Message ?? "Error updating subcategory.";
            return View(subCategoryDto);
        }

        // GET: /SubCategory/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _subCategoryService.GetSubCategoryByIdAsync(id);
            if (response == null || !response.IsSuccess || response.Result == null)
            {
                TempData["error"] = "Subcategory not found.";
                return RedirectToAction(nameof(Index));
            }

            var subCategory = JsonConvert.DeserializeObject<SubCategoryDto>(response.Result.ToString()!);
            return View(subCategory);
        }

        // POST: /SubCategory/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(SubCategoryDto subCategoryDto)
        {
            var response = await _subCategoryService.DeleteSubCategoryAsync(subCategoryDto.Id);
            if (response != null && response.IsSuccess)
            {
                TempData["success"] = "Subcategory deleted successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["error"] = response?.Message ?? "Error deleting subcategory.";
            }
            return View(subCategoryDto);
        }
    }
}
