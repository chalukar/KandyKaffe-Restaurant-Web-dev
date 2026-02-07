using System.Net.Http;
using KandyKaffe.Service.CategoryAPI.Models.Dto;
using KandyKaffe.Service.CategoryAPI.Service.IService;
using KandyKaffe.Services.CategoryAPI.Models.Dto;
using Newtonsoft.Json;

namespace KandyKaffe.Service.CategoryAPI.Service
{
    public class ProductService : IProductService
    {
        private readonly HttpClient _httpClient;

        public ProductService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<bool> HasProductsForSubCategory(int subCategoryId)
        {
            var response = await _httpClient.GetAsync($"api/product/exists/subcategory/{subCategoryId}");
            if (!response.IsSuccessStatusCode)
            {
                return false;
            }

            var apiContent = await response.Content.ReadAsStringAsync();
            var resp = JsonConvert.DeserializeObject<ResponseDto>(apiContent);
            if (resp != null && resp.IsSuccess && resp.Result != null)
            {
                return Convert.ToBoolean(resp.Result);
            }

            return false;
        }
    }
}

