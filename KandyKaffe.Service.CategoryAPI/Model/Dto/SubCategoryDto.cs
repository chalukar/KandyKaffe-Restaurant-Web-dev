namespace KandyKaffe.Service.CategoryAPI.Models.Dto
{
    public class SubCategoryDto
    {
        public int Id { get; set; }
        public string SubCategoryCode { get; set; } = string.Empty;
        public string SubCategoryName { get; set; } = string.Empty;
        public string? SubCategoryDescription { get; set; }
        public int CategoryId { get; set; }
        public string? CategoryName { get; set; }
    }
}