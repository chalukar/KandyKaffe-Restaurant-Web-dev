using AutoMapper;
using KandyKaffe.Service.CategoryAPI.Models;
using KandyKaffe.Service.CategoryAPI.Models.Dto;
using KandyKaffe.Service.CategoryAPI.Service.IService;
using KandyKaffe.Services.CategoryAPI.Models.Dto;
using KandyKaffe.Services.Categoty.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace KandyKaffe.Services.CategoryAPI.Controllers
{
    [Route("api/category")]
    [ApiController]
    //[Authorize]
    public class CategoryAPIController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly ResponseDto _response;
        private readonly IMapper _mapper;
        private readonly IProductService _productService;

        public CategoryAPIController(AppDbContext db, IMapper mapper, IProductService productService)
        {
            _db = db;
            _mapper = mapper;
            _response = new ResponseDto();
            _productService = productService;
        }

        [HttpGet]
        //[Authorize(Roles = "ADMIN")]
        public ResponseDto GetAll()
        {
            try
            {
                IEnumerable<Category> objList = _db.Categories.ToList();
                _response.Result = _mapper.Map<IEnumerable<CategoryDto>>(objList);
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
        public ResponseDto Get(int id)
        {
            try
            {
                Category obj = _db.Categories.First(u => u.Id == id);
                _response.Result = _mapper.Map<CategoryDto>(obj);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }
            return _response;
        }

        [HttpGet]
        [Route("GetByCode/{code}")]
        [Authorize(Roles = "Admin,SuperAdmin")]
        public ResponseDto GetByCode(string code)
        {
            try
            {
                Category obj = _db.Categories.First(u => u.CategoryCode.ToLower() == code.ToLower());
                _response.Result = _mapper.Map<CategoryDto>(obj);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }
            return _response;
        }

        [HttpPost]
        //[Authorize(Roles ="ADMIN")]
        public ResponseDto Post([FromBody] CategoryDto CategoryDto)
        {
            try
            {
                // Check if CategoryName already exists (unique constraint)
                if (_db.Categories.Any(c => c.CategoryName.ToLower() == CategoryDto.CategoryName.ToLower()))
                {
                    _response.IsSuccess = false;
                    _response.Message = "Category name already exists. Please use a different name.";
                    return _response;
                }

                // Check if CategoryCode already exists
                if (_db.Categories.Any(c => c.CategoryCode.ToLower() == CategoryDto.CategoryCode.ToLower()))
                {
                    _response.IsSuccess = false;
                    _response.Message = "Category code already exists. Please use a different code.";
                    return _response;
                }

                Category obj = _mapper.Map<Category>(CategoryDto);
                
                // Ensure CategoryDescription is not null (set to empty string if null)
                if (string.IsNullOrEmpty(obj.CategoryDescription))
                {
                    obj.CategoryDescription = string.Empty;
                }

                _db.Categories.Add(obj);
                _db.SaveChanges();
                _response.Result = _mapper.Map<CategoryDto>(obj);
            }
            catch (DbUpdateException dbEx)
            {
                _response.IsSuccess = false;
                // Check for unique constraint violation
                if (dbEx.InnerException != null && dbEx.InnerException.Message.Contains("UNIQUE"))
                {
                    _response.Message = "A category with this name or code already exists. Please use a different name or code.";
                }
                else
                {
                    _response.Message = dbEx.InnerException?.Message ?? dbEx.Message;
                }
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.InnerException?.Message ?? ex.Message;
            }
            return _response;
        }

        [HttpPut]
        //[Authorize(Roles = "ADMIN")]
        public ResponseDto Put([FromBody] CategoryDto CategoryDto)
        {
            try
            {
                Category obj = _mapper.Map<Category>(CategoryDto);
                _db.Categories.Update(obj);
                _db.SaveChanges();
                _response.Result = _mapper.Map<CategoryDto>(obj);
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
        //[Authorize(Roles = "ADMIN")]
        public async Task<ResponseDto> Delete(int id)
        {
            try
            {
                var category = await _db.Categories.FirstOrDefaultAsync(u => u.Id == id);
                if (category == null)
                {
                    _response.IsSuccess = false;
                    _response.Message = "Category not found.";
                    return _response;
                }

                var subCategoryIds = await _db.SubCategories
                    .Where(sc => sc.CategoryId == id)
                    .Select(sc => sc.Id)
                    .ToListAsync();

                foreach (var subCategoryId in subCategoryIds)
                {
                    if (await _productService.HasProductsForSubCategory(subCategoryId))
                    {
                        _response.IsSuccess = false;
                        _response.Message = "Cannot delete category because products exist within its subcategories.";
                        return _response;
                    }
                }

                _db.Categories.Remove(category);
                await _db.SaveChangesAsync();
                _response.Result = true;
                _response.Message = "Category deleted successfully.";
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
