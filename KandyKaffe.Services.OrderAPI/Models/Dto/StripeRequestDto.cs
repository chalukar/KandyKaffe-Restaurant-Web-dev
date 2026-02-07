namespace KandyKaffe.Services.OrderAPI.Models.Dto
{
    public class StripeRequestDto
    {
        public string? StripSessionUrl { get; set; }
        public string? StripSessionId { get; set; }
        public string ApprovedUrl { get; set; }
        public string CancelledUrl { get; set; }

        public OrderHeaderDto OrderHeader { get; set; }
    }
}
