using KandyKaffeWeb_.Models;
using KandyKaffeWeb_.Service.IService;
using KandyKaffeWeb_.Utility;
using KandyKaffeWeb_.Models;
using static KandyKaffeWeb_.Utility.SD;
using KandyKaffeWeb_Models;

namespace KandyKaffeWeb_.Service
{
    public class SubCategoryService : ISubCategoryService
    {
        private readonly IBaseService _baseService;

        public SubCategoryService(IBaseService baseService)
        {
            _baseService = baseService;
        }

        public async Task<ResponseDto?> GetSubCategoryAsync(string subCategoryCode)
        {
            return await _baseService.SendAsync(new RequestDto()
            {
                ApiType = ApiType.GET,
                Url = SD.SubCategoryAPIBase + "/api/subcategory/GetByCode/" + subCategoryCode
            });
        }

        public async Task<ResponseDto?> GetAllSubCategoryAsync()
        {
            return await _baseService.SendAsync(new RequestDto()
            {
                ApiType = ApiType.GET,
                Url = SD.SubCategoryAPIBase + "/api/subcategory" 
            });

        }

        public async Task<ResponseDto?> GetSubCategoryByIdAsync(int id)
        {
            return await _baseService.SendAsync(new RequestDto()
            {
                ApiType = ApiType.GET,
                Url = SD.SubCategoryAPIBase + "/api/subcategory/" + id
            });
        }

        public async Task<ResponseDto?> DeleteSubCategoryAsync(int id)
        {
            return await _baseService.SendAsync(new RequestDto()
            {
                ApiType = ApiType.DELETE,
                Url = SD.SubCategoryAPIBase + "/api/subcategory/" + id
            });
        }

        public async Task<ResponseDto?> UpdateSubCategoryAsync(SubCategoryDto subCategoryDto)
        {
            return await _baseService.SendAsync(new RequestDto()
            {
                ApiType = ApiType.PUT,
                Data = subCategoryDto,
                Url = SD.SubCategoryAPIBase + "/api/subcategory/"
            });
        }

        public async Task<ResponseDto?> CreateSubCategoryAsync(SubCategoryDto subCategoryDto)
        {
            return await _baseService.SendAsync(new RequestDto()
            {
                ApiType = ApiType.POST,
                Data = subCategoryDto,
                Url = SD.SubCategoryAPIBase + "/api/subcategory/"
            });
        }
    }
}
