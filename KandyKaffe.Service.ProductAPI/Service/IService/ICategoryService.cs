using KandyKaffe.Services.ProductAPI.Models.Dto;

namespace KandyKaffe.Services.ProductAPI.Service.IService
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryDto>> GetCategory();
    }
}
