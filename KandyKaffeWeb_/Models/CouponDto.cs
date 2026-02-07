using System.ComponentModel.DataAnnotations;

namespace KandyKaffeWeb_.Models
{
    public class CouponDto
    {
        public int CouponId { get; set; }
        
        [Required(ErrorMessage = "Coupon code is required.")]
        [RegularExpression(@"^[A-Z0-9]+$", ErrorMessage = "Coupon code can only contain letters and numbers (no spaces or special characters).")]
        [StringLength(20, MinimumLength = 2, ErrorMessage = "Coupon code must be between 2 and 20 characters.")]
        public string CouponCode { get; set; }
        
		public double DiscountAmount { get; set; }
		public int MinAmount { get; set; }

    }
}
