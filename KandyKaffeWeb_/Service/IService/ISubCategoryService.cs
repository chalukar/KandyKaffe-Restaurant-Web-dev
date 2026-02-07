
using KandyKaffeWeb_.Models;
using KandyKaffeWeb_Models;


namespace KandyKaffeWeb_.Service.IService
{
    public interface ISubCategoryService
    {
        Task<ResponseDto?> GetSubCategoryAsync(string subCategoryCode);
        Task<ResponseDto?> GetAllSubCategoryAsync();
        Task<ResponseDto?> GetSubCategoryByIdAsync(int id);
        Task<ResponseDto?> CreateSubCategoryAsync(SubCategoryDto subCategoryDto);
        Task<ResponseDto?> UpdateSubCategoryAsync(SubCategoryDto subCategoryDto);
        Task<ResponseDto?> DeleteSubCategoryAsync(int id);

    }
}
