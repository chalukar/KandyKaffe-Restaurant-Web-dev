namespace KandyKaffe.Service.CategoryAPI.Models.Dto
{
    public class CategoryDto
    {
        public int Id { get; set; }
        public string CategoryCode { get; set; }
        public string CategoryName { get; set; }
        public string? CategoryDescription { get; set; }
        public List<SubCategoryDto> SubCategories { get; set; } = new();
    }
}
