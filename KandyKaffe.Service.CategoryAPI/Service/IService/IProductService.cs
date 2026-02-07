using System.Threading.Tasks;

namespace KandyKaffe.Service.CategoryAPI.Service.IService
{
    public interface IProductService
    {
        Task<bool> HasProductsForSubCategory(int subCategoryId);
    }
}

