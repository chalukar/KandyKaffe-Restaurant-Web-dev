using AutoMapper;
using KandyKaffe.Service.CategoryAPI.Models.Dto;
using KandyKaffe.Service.CategoryAPI.Service.IService;
using KandyKaffe.Services.CategoryAPI.Model;
using KandyKaffe.Services.CategoryAPI.Models.Dto;
using KandyKaffe.Services.Categoty.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace KandyKaffe.Services.CategoryAPI.Controllers
{

    [Route("api/subcategory")]
    [ApiController]
    public class SubCategoryAPIController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly ResponseDto _response;
        private readonly IMapper _mapper;
        private readonly IProductService _productService;

        public SubCategoryAPIController(AppDbContext db, IMapper mapper, IProductService productService)
        {
            _db = db;
            _mapper = mapper;
            _response = new ResponseDto();
            _productService = productService;
        }

        // GET: api/subcategory
        [HttpGet]
        public async Task<ResponseDto> GetAll()
        {
            var subCategories = await _db.SubCategories.Include(s => s.Category).ToListAsync();

            _response.Result = subCategories.Select(s => new SubCategoryDto
            {
                Id = s.Id,
                SubCategoryCode = s.SubCategoryCode,
                SubCategoryName = s.SubCategoryName,
                SubCategoryDescription = s.SubCategoryDescription,
                CategoryId = s.CategoryId,
                CategoryName = s.Category?.CategoryName
            });

            return _response;
        }

        // GET: api/subcategory/{id}
        [HttpGet("{id}")]
        public async Task<ResponseDto> GetById(int id)
        {
            var subCategory = await _db.SubCategories
                .Include(s => s.Category)
                .FirstOrDefaultAsync(s => s.Id == id);
            if (subCategory == null)
            {
                _response.IsSuccess = false;
                _response.Message = "Subcategory not found.";
                return _response;
            }

            _response.Result = new SubCategoryDto
            {
                Id = subCategory.Id,
                SubCategoryCode = subCategory.SubCategoryCode,
                SubCategoryName = subCategory.SubCategoryName,
                SubCategoryDescription = subCategory.SubCategoryDescription,
                CategoryId = subCategory.CategoryId,
                CategoryName = subCategory.Category?.CategoryName
            };

            return _response;
        }

        // GET: api/subcategory/GetByCode/{subCategoryCode}
        [HttpGet("GetByCode/{subCategoryCode}")]
        public async Task<ResponseDto> GetByCode(string subCategoryCode)
        {
            var subCategory = await _db.SubCategories
                .Include(s => s.Category)
                .FirstOrDefaultAsync(x => x.SubCategoryCode == subCategoryCode);

            if (subCategory == null)
            {
                _response.IsSuccess = false;
                _response.Message = "Subcategory not found.";
                return _response;
            }

            _response.Result = new SubCategoryDto
            {
                Id = subCategory.Id,
                SubCategoryCode = subCategory.SubCategoryCode,
                SubCategoryName = subCategory.SubCategoryName,
                SubCategoryDescription = subCategory.SubCategoryDescription,
                CategoryId = subCategory.CategoryId,
                CategoryName = subCategory.Category?.CategoryName
            };
            return _response;
        }

        // POST: api/subcategory
        [HttpPost]
        public async Task<ResponseDto> Create([FromBody] SubCategoryDto dto)
        {
            if (!await _db.Categories.AnyAsync(c => c.Id == dto.CategoryId))
            {
                _response.IsSuccess = false;
                _response.Message = "Invalid parent category.";
                return _response;
            }

            bool exists = await _db.SubCategories.AnyAsync(s =>
                s.CategoryId == dto.CategoryId &&
                s.SubCategoryName.ToLower() == dto.SubCategoryName.ToLower());

            if (exists)
            {
                _response.IsSuccess = false;
                _response.Message = "Subcategory already exists.";
                return _response;
            }

            var subCategory = new SubCategory
            {
                SubCategoryCode = dto.SubCategoryCode,
                SubCategoryName = dto.SubCategoryName,
                SubCategoryDescription = dto.SubCategoryDescription,
                CategoryId = dto.CategoryId
            };

            _db.SubCategories.Add(subCategory);
            await _db.SaveChangesAsync();

            var categoryName = await _db.Categories
                .Where(c => c.Id == subCategory.CategoryId)
                .Select(c => c.CategoryName)
                .FirstOrDefaultAsync();

            _response.Message = "Subcategory created successfully.";
            _response.Result = new SubCategoryDto
            {
                Id = subCategory.Id,
                SubCategoryCode = subCategory.SubCategoryCode,
                SubCategoryName = subCategory.SubCategoryName,
                SubCategoryDescription = subCategory.SubCategoryDescription,
                CategoryId = subCategory.CategoryId,
                CategoryName = categoryName
            };
            return _response;
        }

        // PUT: api/subcategory
        [HttpPut]
        public async Task<ResponseDto> Update([FromBody] SubCategoryDto dto)
        {
            var subCategory = await _db.SubCategories.FindAsync(dto.Id);
            if (subCategory == null)
            {
                _response.IsSuccess = false;
                _response.Message = "Subcategory not found.";
                return _response;
            }

            subCategory.SubCategoryCode = dto.SubCategoryCode;
            subCategory.SubCategoryName = dto.SubCategoryName;
            subCategory.SubCategoryDescription = dto.SubCategoryDescription;
            subCategory.CategoryId = dto.CategoryId;

            _db.SubCategories.Update(subCategory);
            await _db.SaveChangesAsync();

            var categoryName = await _db.Categories
                .Where(c => c.Id == subCategory.CategoryId)
                .Select(c => c.CategoryName)
                .FirstOrDefaultAsync();

            _response.Message = "Subcategory updated successfully.";
            _response.Result = new SubCategoryDto
            {
                Id = subCategory.Id,
                SubCategoryCode = subCategory.SubCategoryCode,
                SubCategoryName = subCategory.SubCategoryName,
                SubCategoryDescription = subCategory.SubCategoryDescription,
                CategoryId = subCategory.CategoryId,
                CategoryName = categoryName
            };
            return _response;
        }

        // DELETE: api/subcategory/{id}
        [HttpDelete("{id}")]
        public async Task<ResponseDto> Delete(int id)
        {
            var subCategory = await _db.SubCategories.FindAsync(id);
            if (subCategory == null)
            {
                _response.IsSuccess = false;
                _response.Message = "Subcategory not found.";
                return _response;
            }

            bool hasProducts = await _productService.HasProductsForSubCategory(id);
            if (hasProducts)
            {
                _response.IsSuccess = false;
                _response.Message = "Cannot delete subcategory because products are associated with it.";
                return _response;
            }

            _db.SubCategories.Remove(subCategory);
            await _db.SaveChangesAsync();

            _response.Message = "Subcategory deleted successfully.";
            return _response;
        }
    }
}

