using AutoMapper;
using KandyKaffe.Services.ProductAPI.Data;
using KandyKaffe.Services.ProductAPI.Models;
using KandyKaffe.Services.ProductAPI.Models.Dto;
using KandyKaffe.Services.ProductAPI.Service.IService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;


namespace KandyKaffe.Services.ProductAPI.Controllers
{
    [Route("api/product")]
    [ApiController]
    //[Authorize]
    public class ProductAPIController : ControllerBase
    {
        private readonly AppDbContext _db;
        private ResponseDto _response;
        private IMapper _mapper;
        private readonly ISubCategoryService _subCategoryService;

        public ProductAPIController(AppDbContext db, IMapper mapper, ISubCategoryService subCategoryService)
        {
            _db = db;
            _mapper = mapper;
            _response = new ResponseDto();
            _subCategoryService = subCategoryService;
        }

        [HttpGet]
        //[Authorize(Roles = "ADMIN")]
        public async Task<ResponseDto> GetAll()
        {
            try
            {
                var productList = await _db.Products.ToListAsync();
                var productDtoList = _mapper.Map<IEnumerable<ProductDto>>(productList);
                var subCategoryList = (await _subCategoryService.GetSubCategory()).ToList();
                foreach (var product in productDtoList)
                {
                    product.SubCategory = subCategoryList.FirstOrDefault(c => c.Id == product.SubCategoryId);
                }
                _response.Result = productDtoList;
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }
            return _response;
        }

        [HttpGet]
        [Route("{id:int}")]
        //[Authorize(Roles = "ADMIN")]
        public async Task<ResponseDto> Get(int id)
        {
            try
            {
                Product? obj = await _db.Products.FirstOrDefaultAsync(u => u.ProductId == id);
                if (obj == null)
                {
                    _response.IsSuccess = false;
                    _response.Message = "Product not found";
                    return _response;
                }

                var productDto = _mapper.Map<ProductDto?>(obj);
                var subCategoryList = await _subCategoryService.GetSubCategory();
                productDto.SubCategory = subCategoryList.FirstOrDefault(c => c.Id == productDto.SubCategoryId);

                _response.IsSuccess = true;
                _response.Result = productDto;
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }
            return _response;
        }

        [HttpPost]
        [Authorize(Roles ="Admin,SuperAdmin")]

        public async Task<ResponseDto> Post(ProductDto productDto)
        {
            if (productDto == null || productDto.SubCategoryId <= 0)
            {
                _response.IsSuccess = false;
                _response.Message = "Invalid product or subcategory data.";
                return _response;
            }
            try
            {
                var subCategoryDtos = await _subCategoryService.GetSubCategory();
                var subCategory = subCategoryDtos?.FirstOrDefault(c => c.Id == productDto.SubCategoryId);

                if (subCategory == null)
                {
                    _response.IsSuccess = false;
                    _response.Message = "Subcategory not found.";
                    return _response;
                }

                productDto.SubCategory = subCategory;
                Product product = _mapper.Map<Product>(productDto);
                _db.Products.Add(product);
                await _db.SaveChangesAsync();

                if(productDto.Image != null)
                {
                    string fileExtension = Path.GetExtension(productDto.Image.FileName);
                    string fileName = $"{product.ProductId}_{DateTime.Now:yyyyMMddHHmmss}{fileExtension}";
                    string filePath = @"wwwroot\ProductImages\" + fileName;
                    var filePathDirectory = Path.Combine(Directory.GetCurrentDirectory(), filePath);
                    using (var stream = new FileStream(filePathDirectory, FileMode.Create))
                    {
                        await productDto.Image.CopyToAsync(stream);
                    }
                    var baseUrl = $"{HttpContext.Request.Scheme}://{HttpContext.Request.Host.Value}{HttpContext.Request.PathBase.Value}";
                    product.ImageUrl = baseUrl + "/ProductImages/" + fileName;
                    product.ImageLocalPath = filePath;

                }
                else {
                    product.ImageUrl = "https://placehold.co/600x400";

                }

                _db.Products.Update(product);
                await _db.SaveChangesAsync();

                var resultDto = _mapper.Map<ProductDto>(product);
                resultDto.SubCategory = subCategory;

                _response.IsSuccess = true;
                _response.Result = resultDto;
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }
            return _response;
        }
    
        [HttpPut]
        [Authorize(Roles = "Admin,SuperAdmin")]
        public async Task<ResponseDto> Put(ProductDto productDto)
        {
            try
            {
                if (productDto == null || productDto.SubCategoryId <= 0)
                {
                    _response.IsSuccess = false;
                    _response.Message = "Invalid product or subcategory data.";
                    return _response;
                }

                var subCategoryDtos = await _subCategoryService.GetSubCategory();
                var subCategory = subCategoryDtos?.FirstOrDefault(c => c.Id == productDto.SubCategoryId);
                if (subCategory == null)
                {
                    _response.IsSuccess = false;
                    _response.Message = "Subcategory not found.";
                    return _response;
                }

                // Get existing product to preserve image if not updating
                var existingProduct = await _db.Products.FindAsync(productDto.ProductId);
                if (existingProduct == null)
                {
                    _response.IsSuccess = false;
                    _response.Message = "Product not found.";
                    return _response;
                }

                // Preserve existing image URL and path
                string existingImageUrl = existingProduct.ImageUrl;
                string existingImageLocalPath = existingProduct.ImageLocalPath;

                // Update the existing tracked entity instead of creating a new one
                productDto.SubCategory = subCategory;
                
                // Update properties from DTO to existing entity
                existingProduct.Name = productDto.Name;
                existingProduct.Price = productDto.Price;
                existingProduct.Description = productDto.Description;
                existingProduct.SubCategoryId = productDto.SubCategoryId;
                existingProduct.IsActive = productDto.IsActive;

                // Handle image upload if new image is provided
                if (productDto.Image != null && productDto.Image.Length > 0)
                {
                    // Delete old image file if it exists
                    if (!string.IsNullOrEmpty(existingImageLocalPath))
                    {
                        var oldFilePathDirectory = Path.Combine(Directory.GetCurrentDirectory(), existingImageLocalPath);
                        FileInfo file = new FileInfo(oldFilePathDirectory);
                        if (file.Exists)
                        {
                            file.Delete();
                        }
                    }

                    // Save new image with timestamp to prevent caching issues
                    string fileExtension = Path.GetExtension(productDto.Image.FileName);
                    string fileName = $"{existingProduct.ProductId}_{DateTime.Now:yyyyMMddHHmmss}{fileExtension}";
                    string filePath = @"wwwroot\ProductImages\" + fileName;
                    var filePathDirectory = Path.Combine(Directory.GetCurrentDirectory(), filePath);
                    
                    // Ensure directory exists
                    var directory = Path.GetDirectoryName(filePathDirectory);
                    if (!Directory.Exists(directory))
                    {
                        Directory.CreateDirectory(directory);
                    }

                    using (var stream = new FileStream(filePathDirectory, FileMode.Create))
                    {
                        await productDto.Image.CopyToAsync(stream);
                    }
                    
                    var baseUrl = $"{HttpContext.Request.Scheme}://{HttpContext.Request.Host.Value}{HttpContext.Request.PathBase.Value}";
                    existingProduct.ImageUrl = baseUrl + "/ProductImages/" + fileName;
                    existingProduct.ImageLocalPath = filePath;
                }
                // If no new image, existing image URL and path are already preserved in existingProduct

                // Save changes to the tracked entity
                await _db.SaveChangesAsync();

                var resultDto = _mapper.Map<ProductDto>(existingProduct);
                resultDto.SubCategory = subCategory;
                _response.Result = resultDto;
                _response.IsSuccess = true;
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }
            return _response;
        }

        [HttpDelete]
        [Route("{id:int}")]
        [Authorize(Roles = "Admin,SuperAdmin")]
        public ResponseDto Delete(int id)
        {
            try
            {
                Product obj = _db.Products.First(u => u.ProductId == id);
                if(!string.IsNullOrEmpty(obj.ImageLocalPath))
                {
                    var filePathDirectory = Path.Combine(Directory.GetCurrentDirectory(), obj.ImageLocalPath);
                    FileInfo file = new FileInfo(filePathDirectory);
                    if (file.Exists)
                    {
                        file.Delete();
                    }

                }
                _db.Products.Remove(obj);
                _db.SaveChanges();
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }
            return _response;
        }

        private async Task AttachSubCategory(ProductDto product)
        {
            if (product == null)
            {
                return;
            }

            var response = await _subCategoryService.GetSubCategory();
            if (response != null)
            {
                product.SubCategory = response.FirstOrDefault(sc => sc.Id == product.SubCategoryId);
            }
        }

        [HttpGet("exists/subcategory/{subCategoryId}")]
        public async Task<ResponseDto> ExistsForSubCategory(int subCategoryId)
        {
            try
            {
                bool exists = await _db.Products.AnyAsync(p => p.SubCategoryId == subCategoryId);
                _response.Result = exists;
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }

            return _response;
        }
    }
}
