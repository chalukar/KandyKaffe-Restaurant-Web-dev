using KandyKaffe.Services.ProductAPI.Models.Dto;
using KandyKaffe.Services.ProductAPI.Service.IService;
using Newtonsoft.Json;

namespace KandyKaffe.Services.ProductAPI.Service
{
    public class CategoryService : ICategoryService
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public CategoryService(IHttpClientFactory ClientFactory)
        {
            _httpClientFactory = ClientFactory;
        }

        public async Task<IEnumerable<CategoryDto>> GetCategory()
        {
            var client = _httpClientFactory.CreateClient("Category");
            var response = await client.GetAsync($"/api/category");
            var apiContet = await response.Content.ReadAsStringAsync();
            var resp = JsonConvert.DeserializeObject<ResponseDto>(apiContet);
            if (resp.IsSuccess)
            {
                return JsonConvert.DeserializeObject<IEnumerable<CategoryDto>>(Convert.ToString(resp.Result));
            }
            return new List<CategoryDto>();
        }
    }
}
