using System.ComponentModel.DataAnnotations;

namespace KandyKaffe.Services.CartAPI.Models.Dto
{
    public class ProductDto
    {
        public int ProductId { get; set; }
        public string Name { get; set; } = string.Empty;
        public double Price { get; set; }
        public string Description { get; set; } = string.Empty;
        public int SubCategoryId { get; set; }
        public SubCategoryDto? SubCategory { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}
