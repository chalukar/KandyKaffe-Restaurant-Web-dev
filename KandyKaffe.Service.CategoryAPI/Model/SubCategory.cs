using KandyKaffe.Service.CategoryAPI.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KandyKaffe.Services.CategoryAPI.Model
{
    public class SubCategory
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string SubCategoryCode { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string SubCategoryName { get; set; } = string.Empty;

        public string? SubCategoryDescription { get; set; }

        [ForeignKey("Category")]
        public int CategoryId { get; set; }

        public Category Category { get; set; } = null!;
    }
}
