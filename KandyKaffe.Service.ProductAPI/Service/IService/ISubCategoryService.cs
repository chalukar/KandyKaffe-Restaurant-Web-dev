using KandyKaffe.Services.ProductAPI.Models.Dto;

namespace KandyKaffe.Services.ProductAPI.Service.IService
{
    public interface ISubCategoryService
    {
        Task<IEnumerable<SubCategoryDto>> GetSubCategory();
    }
}
