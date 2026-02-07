using KandyKaffe.Services.ProductAPI.Models.Dto;
using KandyKaffe.Services.ProductAPI.Service.IService;
using Newtonsoft.Json;

namespace KandyKaffe.Services.ProductAPI.Service
{
    public class SubCategoryService : ISubCategoryService
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public SubCategoryService(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IEnumerable<SubCategoryDto>> GetSubCategory()
        {
            var client = _httpClientFactory.CreateClient("Category");
            var response = await client.GetAsync("/api/subcategory");
            var apiContent = await response.Content.ReadAsStringAsync();
            var resp = JsonConvert.DeserializeObject<ResponseDto>(apiContent);

            if (resp != null && resp.IsSuccess)
            {
                return JsonConvert.DeserializeObject<IEnumerable<SubCategoryDto>>(Convert.ToString(resp.Result))
                       ?? new List<SubCategoryDto>();
            }

            return new List<SubCategoryDto>();
        }
    }
}

