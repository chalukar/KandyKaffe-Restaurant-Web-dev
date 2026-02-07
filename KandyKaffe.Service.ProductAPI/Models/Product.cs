using System.ComponentModel.DataAnnotations;

namespace KandyKaffe.Services.ProductAPI.Models
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }
        [Required]
        [Range(1,1000)]
        public double Price { get; set; }
        [MaxLength(1000)]
        public string Description { get; set; }
        
        // Foreign key reference to SubCategory in CategoryAPI
        // The actual SubCategory data is fetched via HTTP service call
        public int SubCategoryId { get; set; }

        public string? ImageUrl { get; set; }
        public string? ImageLocalPath { get; set; }
        public bool IsActive { get; set; }
	}
}
