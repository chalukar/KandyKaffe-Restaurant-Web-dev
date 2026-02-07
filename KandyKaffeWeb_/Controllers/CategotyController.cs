using KandyKaffeWeb_.Models;
using KandyKaffeWeb_.Service;
using KandyKaffeWeb_.Service.IService;
using KandyKaffeWeb_.Service.IService;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace KandyKaffeWeb_.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ICategoryService _categoryService;
        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }
        public async Task<IActionResult> CategoryIndex()
        {
            List<CategoryDto>? list = new();
            ResponseDto responseDto = await _categoryService.GetAllCategoryAsync();
            if (responseDto != null && responseDto.IsSuccess)
            {
                list = JsonConvert.DeserializeObject<List<CategoryDto>>(Convert.ToString(responseDto.Result));
            }
            else
            {
                TempData["error"] = responseDto?.Message;
            }
            return View(list);
        }

        public async Task<IActionResult> CategoryCreate()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CategoryCreate(CategoryDto categoryDto)
        {
            if (ModelState.IsValid)
            {
                ResponseDto responseDto = await _categoryService.CreateCategoryAsync(categoryDto);
                if (responseDto != null && responseDto.IsSuccess)
                {
                    TempData["success"] = "Category created successfully";
                    return RedirectToAction(nameof(CategoryIndex));
                }
                else
                {
                    TempData["error"] = responseDto?.Message;
                }
            }
            return View(categoryDto);
        }


        public async Task<IActionResult> CategoryDelete(int CategoryId)
        {
            ResponseDto responseDto = await _categoryService.GetCategoryByIdAsync(CategoryId);
            if (responseDto != null && responseDto.IsSuccess)
            {
                CategoryDto? model = JsonConvert.DeserializeObject<CategoryDto>(Convert.ToString(responseDto.Result));
                return View(model);
            }
            else
            {
                TempData["error"] = responseDto?.Message;
            }
            return NotFound();
        }

        [HttpPost]
        public async Task<IActionResult> CategoryDelete(CategoryDto CategoryDto)
        {
            ResponseDto responseDto = await _categoryService.DeleteCategoryAsync(CategoryDto.Id);
            if (responseDto != null && responseDto.IsSuccess)
            {
                TempData["success"] = "Category deleted successfully";
                return RedirectToAction(nameof(CategoryIndex));
            }
            else
            {
                TempData["error"] = responseDto?.Message;
            }
            return View(CategoryDto);
        }

        // GET: /Category/CategoryUpdate
        public async Task<IActionResult> CategoryUpdate(int categoryId)
        {
            var responseDto = await _categoryService.GetCategoryByIdAsync(categoryId);

            if (responseDto != null && responseDto.IsSuccess && responseDto.Result != null)
            {
                var model = JsonConvert.DeserializeObject<CategoryDto>(Convert.ToString(responseDto.Result)!);
                return View(model);
            }

            TempData["error"] = responseDto?.Message ?? "Unable to load category.";
            return RedirectToAction(nameof(CategoryIndex));
        }

        // POST: /Category/CategoryUpdate
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CategoryUpdate(CategoryDto categoryDto)
        {
            if (!ModelState.IsValid)
            {
                TempData["error"] = "Please fix the validation errors.";
                return View(categoryDto);
            }

            var responseDto = await _categoryService.UpdateCategoryAsync(categoryDto);

            if (responseDto != null && responseDto.IsSuccess)
            {
                TempData["success"] = "Category updated successfully";
                return RedirectToAction(nameof(CategoryIndex));
            }

            TempData["error"] = responseDto?.Message ?? "Error updating category.";
            return View(categoryDto);
        }
    }
}
