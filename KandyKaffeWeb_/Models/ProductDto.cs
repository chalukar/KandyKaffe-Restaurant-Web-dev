

using System.ComponentModel.DataAnnotations;
using KandyKaffeWeb_.Utility;
using KandyKaffeWeb_Models;

namespace KandyKaffeWeb_.Models

{
    public class ProductDto
    {
        public int ProductId { get; set; }

        [MaxLength(100, ErrorMessage = "Product name cannot exceed 100 characters.")]
        public string Name { get; set; }

        [Range(1, 1000, ErrorMessage = "Price must be between 1 and 1000.")]
		public double Price { get; set; }

        [MaxLength(1000, ErrorMessage = "Description cannot exceed 1000 characters.")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Please select a subcategory.")]
        public int SubCategoryId { get; set; }

        public SubCategoryDto? SubCategory { get; set; }

        public string? ImageUrl { get; set; }
        public string? ImageLocalPath { get; set; }

        [Required(ErrorMessage = "Please confirm if the product is active.")]
        public bool IsActive { get; set; }

        [Range(1, 100, ErrorMessage = "Count must be between 1 and 100.")]
        public int Count { get; set; } = 1;

        [MaxFileSize (1)]
        [AllowedExtensions(new string[] { ".jpg", ".jpeg", ".png" })]
        public IFormFile? Image { get; set; }
    }

}
