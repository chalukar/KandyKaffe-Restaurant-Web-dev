using KandyKaffe.Services.OrderAPI.Models.Dto;
namespace KandyKaffe.Services.OrderAPI.Service.IService
{
    public interface IProductService
    {
        Task<IEnumerable<ProductDto>> GetProducts();
    }
}
