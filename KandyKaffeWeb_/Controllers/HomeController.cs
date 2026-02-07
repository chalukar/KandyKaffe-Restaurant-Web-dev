using IdentityModel;
using KandyKaffeWeb_.Models;
using KandyKaffeWeb_.Service.IService;
using KandyKaffeWeb_Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;


namespace KandyKaffeWeb_.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
		private readonly IProductService _productService;
        private readonly ISubCategoryService _subCategoryService;
        private readonly ICartService _cartService;

        public HomeController(ILogger<HomeController> logger, IProductService productService, ISubCategoryService subCategoryService, ICartService cartService)
        {
            _logger = logger;
			_productService = productService;
            _subCategoryService = subCategoryService;
            _cartService = cartService;
		}

        public async Task<IActionResult> Index()
        {
            return View(await LoadProductList());

            //List<ProductDto>? productList = new();
            //List<CategoryDto>? categoryList = new();
            //ResponseDto productResponseDto = await _productService.GetAllProductAsync();
            //ResponseDto categoryResponseDto = await _categoryService.GetAllCategoryAsync();

            //if (productResponseDto != null && productResponseDto.IsSuccess && categoryResponseDto != null && categoryResponseDto.IsSuccess)
            //{
            //	productList = JsonConvert.DeserializeObject<List<ProductDto>>(Convert.ToString(productResponseDto.Result));
            //	categoryList = JsonConvert.DeserializeObject<List<CategoryDto>>(Convert.ToString(categoryResponseDto.Result));

            //	if (productList != null && categoryList != null)
            //	{
            //		// Match each product with its category name using CategoryId
            //		foreach (var product in productList)
            //		{
            //			var category = categoryList.FirstOrDefault(c => c.Id == product.CategoryId);
            //			product.CategoryName = category != null ? category.CategoryName : "Unknown"; // Default if Category is missing
            //		}
            //	}
            //}
            //else
            //{
            //	TempData["error"] = productResponseDto?.Message;
            //}
            //return View(productList);
        }

        

        [Authorize]
        public async Task<IActionResult> ProductDetails(int productId)
        {
            try
            {
                // Get the product details by ID
                var productModel = await LoadProductList(productId);

                if (productModel == null)
                {
                    // Show an error message if product is not found or loading failed
                    TempData["error"] = "Product not found.";
                    return View("Error");
                }

                // Return the view with the product details
                return View(productModel);
            }
            catch (Exception ex)
            {
                TempData["error"] = "An error occurred while fetching the product details.";
                _logger.LogError(ex, "Error in ProductDetails");
                return View("Error");
            }
            //CategoryDto categoryModel = new();
            //ProductDto? productModel = new(); 

            //ResponseDto productResponseDto = await _productService.GetProductByIdAsync(productId);

            //if (productResponseDto != null && productResponseDto.IsSuccess)
            //{
            //    productModel = JsonConvert.DeserializeObject<ProductDto>(Convert.ToString(productResponseDto.Result));

            //    if(productModel !=null)
            //    {
            //        int categoryId = productModel.CategoryId; // Extract categoryId

            //        ResponseDto categoryResponseDto = await _categoryService.GetCategoryByIdAsync(categoryId);

            //        if (categoryResponseDto != null && categoryResponseDto.IsSuccess)
            //        {
            //            categoryModel = JsonConvert.DeserializeObject<CategoryDto>(Convert.ToString(categoryResponseDto.Result));
            //            if (categoryModel != null)
            //            {
            //                productModel.CategoryName = categoryModel.CategoryName; // Assign category name to product
            //            }
            //        }
            //        else
            //        {
            //            TempData["error"] = categoryResponseDto?.Message ?? "Category details not found.";
            //        }
            //    }
            //    else
            //    {
            //        TempData["error"] = "Product details not found.";
            //        return RedirectToAction("Index"); // Redirect to another page if product is null
            //    }
            //}
            //else
            //{
            //    TempData["error"] = productResponseDto?.Message ?? "Failed to fetch product details.";
            //    return RedirectToAction("Index");
            //}

            //return View(productModel);
        }

        [Authorize]
        [HttpPost]
        [ActionName("ProductDetails")]
        public async Task<IActionResult> ProductDetails(ProductDto productDto)
        {
            CartDto cartDto = new CartDto()
            {
                CartHeader = new CartHeaderDto
                {
                    UserId = User.Claims.Where(u => u.Type == JwtClaimTypes.Subject)?.FirstOrDefault()?.Value
                }
            };

            CartDetailsDto cartDetails = new CartDetailsDto()
            {
                Count = productDto.Count,
                ProductId = productDto.ProductId,
            };

            List<CartDetailsDto> cartDetailsDtos = new() { cartDetails };
            cartDto.CartDetails = cartDetailsDtos;

            ResponseDto? response = await _cartService.UpsertCartAsync(cartDto);

            if (response != null && response.IsSuccess)
            {
                TempData["success"] = "Item has been added to the Shopping Cart";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["error"] = response?.Message;
            }

            return View(productDto);
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
        public async Task<List<ProductDto>?> LoadProductList()
        {
            try
            {
                ResponseDto? response = await _productService.GetAllProductAsync();
                if (response != null & response.IsSuccess && response.Result != null)
                {
                    var products = JsonConvert.DeserializeObject<List<ProductDto>>(Convert.ToString(response.Result));
                    if (products != null)
                    {
                        await AttachSubCategories(products);
                    }
                    return products ?? new List<ProductDto>();
                }
                return new List<ProductDto>();
            }
            catch (Exception ex)
            {
                TempData["error"] = "An error occurred while loading the product.";
                return new List<ProductDto>();
            }
        }

        private async Task<ProductDto?> LoadProductList(int productId)
        {
            try
            {
                ResponseDto? response = await _productService.GetProductByIdAsync(productId);
 
                if (response != null & response.IsSuccess && response.Result != null)
                {
                    var productDto = JsonConvert.DeserializeObject<ProductDto>(Convert.ToString(response.Result));
                    if (productDto != null)
                    {
                        await AttachSubCategory(productDto);
                    }
                    return productDto;
                }
 
                 // Handle the case when product is not found or API fails
                 TempData["error"] = response?.Message ?? "Failed to load product.";
                 return null;
            }
            catch (Exception ex)
            {
                TempData["error"] = "An error occurred while loading the product.";
                _logger.LogError(ex, "Error in LoadProductList with ID: " + productId);
                return null;
            }
        }

        private async Task AttachSubCategories(IEnumerable<ProductDto> products)
        {
            if (products == null)
            {
                return;
            }

            var response = await _subCategoryService.GetAllSubCategoryAsync();
            if (response != null && response.IsSuccess && response.Result != null)
            {
                var subCategories = JsonConvert.DeserializeObject<List<SubCategoryDto>>(Convert.ToString(response.Result));
                if (subCategories != null)
                {
                    foreach (var product in products)
                    {
                        product.SubCategory = subCategories.FirstOrDefault(sc => sc.Id == product.SubCategoryId);
                    }
                }
            }
        }

        private Task AttachSubCategory(ProductDto product)
        {
            if (product == null)
            {
                return Task.CompletedTask;
            }

            return AttachSubCategories(new[] { product });
        }
    }
}
