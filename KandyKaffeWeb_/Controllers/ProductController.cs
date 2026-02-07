using KandyKaffeWeb_.Models;
using KandyKaffeWeb_.Service.IService;
using KandyKaffeWeb_Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace KandyKaffeWeb_.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService _productService;
        private readonly ISubCategoryService _subCategoryService;

        public ProductController(IProductService productService, ISubCategoryService subCategoryService)
        {
            _productService = productService;
            _subCategoryService = subCategoryService;
        }

        public async Task<IActionResult> ProductIndex()
        {
            return View(await LoadProductList());
        }

        public async Task<List<ProductDto>?> LoadProductList()
        {
            var response = await _productService.GetAllProductAsync();
            if (response != null && response.IsSuccess && response.Result != null)
            {
                var products = JsonConvert.DeserializeObject<List<ProductDto>>(Convert.ToString(response.Result));

                var subCategoryResponse = await _subCategoryService.GetAllSubCategoryAsync();
                if (subCategoryResponse != null && subCategoryResponse.IsSuccess && subCategoryResponse.Result != null)
                {
                    var subCategories = JsonConvert.DeserializeObject<List<SubCategoryDto>>(Convert.ToString(subCategoryResponse.Result));
                    if (products != null && subCategories != null)
                    {
                        foreach (var product in products)
                        {
                            product.SubCategory = subCategories.FirstOrDefault(sc => sc.Id == product.SubCategoryId);
                        }
                    }
                }

                return products ?? new List<ProductDto>();
            }

            TempData["error"] = response?.Message ?? "Unable to load products.";
            return new List<ProductDto>();
        }

        public async Task<IActionResult> ProductCreate()
        {
            await PopulateSubCategories();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProductCreate(ProductDto productDto)
        {
            if (ModelState.IsValid)
            {
                var responseDto = await _productService.CreateProductAsync(productDto);
                if (responseDto != null && responseDto.IsSuccess)
                {
                    TempData["success"] = "Product created successfully";
                    return RedirectToAction(nameof(ProductIndex));
                }

                TempData["error"] = responseDto?.Message ?? "Error creating product.";
            }

            await PopulateSubCategories(productDto.SubCategoryId);
            return View(productDto);
        }

        public async Task<IActionResult> ProductDelete(int productId)
        {
            var responseDto = await _productService.GetProductByIdAsync(productId);
            if (responseDto != null && responseDto.IsSuccess && responseDto.Result != null)
            {
                var model = JsonConvert.DeserializeObject<ProductDto>(Convert.ToString(responseDto.Result));
                if (model != null)
                {
                    await AppendSubCategory(model);
                }
                return View(model);
            }

            TempData["error"] = responseDto?.Message ?? "Unable to load product.";
            return RedirectToAction(nameof(ProductIndex));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProductDelete(ProductDto productDto)
        {
            var responseDto = await _productService.DeleteProductAsync(productDto.ProductId);
            if (responseDto != null && responseDto.IsSuccess)
            {
                TempData["success"] = "Product deleted successfully";
                return RedirectToAction(nameof(ProductIndex));
            }

            TempData["error"] = responseDto?.Message ?? "Error deleting product.";
            await AppendSubCategory(productDto);
            return View(productDto);
        }

        public async Task<IActionResult> ProductEdit(int productId)
        {
            var responseDto = await _productService.GetProductByIdAsync(productId);
            if (responseDto != null && responseDto.IsSuccess && responseDto.Result != null)
            {
                var model = JsonConvert.DeserializeObject<ProductDto>(Convert.ToString(responseDto.Result));
                await PopulateSubCategories(model?.SubCategoryId);
                return View(model);
            }

            TempData["error"] = responseDto?.Message ?? "Unable to load product.";
            return RedirectToAction(nameof(ProductIndex));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProductEdit(ProductDto productDto)
        {
            if (ModelState.IsValid)
            {
                var responseDto = await _productService.UpdateProductAsync(productDto);
                if (responseDto != null && responseDto.IsSuccess)
                {
                    TempData["success"] = "Product updated successfully";
                    return RedirectToAction(nameof(ProductIndex));
                }

                TempData["error"] = responseDto?.Message ?? "Error updating product.";
            }

            await PopulateSubCategories(productDto.SubCategoryId);
            return View(productDto);
        }

        private async Task PopulateSubCategories(int? selectedSubCategoryId = null)
        {
            var response = await _subCategoryService.GetAllSubCategoryAsync();
            if (response != null && response.IsSuccess && response.Result != null)
            {
                var subCategories = JsonConvert.DeserializeObject<List<SubCategoryDto>>(Convert.ToString(response.Result)) ?? new List<SubCategoryDto>();
                ViewBag.SubCategoryList = new SelectList(subCategories, "Id", "SubCategoryName", selectedSubCategoryId);
            }
            else
            {
                ViewBag.SubCategoryList = new SelectList(Enumerable.Empty<SubCategoryDto>(), "Id", "SubCategoryName");
                TempData["error"] = response?.Message ?? "Unable to load subcategories.";
            }
        }

        private async Task AppendSubCategory(ProductDto product)
        {
            if (product == null)
            {
                return;
            }

            var response = await _subCategoryService.GetAllSubCategoryAsync();
            if (response != null && response.IsSuccess && response.Result != null)
            {
                var subCategories = JsonConvert.DeserializeObject<List<SubCategoryDto>>(Convert.ToString(response.Result));
                product.SubCategory = subCategories?.FirstOrDefault(sc => sc.Id == product.SubCategoryId);
            }
        }
    }
}
