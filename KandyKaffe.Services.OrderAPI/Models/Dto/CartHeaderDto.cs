
namespace KandyKaffe.Services.OrderAPI.Models.Dto
{
    public class CartHeaderDto
    {
        public int CartHeaderId { get; set; }
        public string? UserId { get; set; }
        public string? CouponCode { get; set; }
        public double Discount { get; set; }
        public double CartTotal { get; set; }

        public string? FirstName { get; set; }
  
        public string? LastName { get; set; }
   
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? ZipCode { get; set; }
        public string? Notes { get; set; }
        public bool ChkSameBillingAddress { get; set; }
        public bool ChkDbSave { get; set; }
        public DateTime? CreatedOn { get; set; } 
        public DateTime? ModifiedOn { get; set; } 




    }
}
