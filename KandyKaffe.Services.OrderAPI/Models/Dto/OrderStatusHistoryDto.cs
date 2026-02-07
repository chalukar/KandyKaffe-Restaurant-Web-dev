namespace KandyKaffe.Services.OrderAPI.Models.Dto
{
    public class OrderStatusHistoryDto
    {
        public int OrderStatusHistoryId { get; set; }
        public int OrderHeaderId { get; set; }

        public string? OldStatus { get; set; }
        public string? NewStatus { get; set; }

        public DateTime ChangedAt { get; set; }
        public string? ChangedBy { get; set; }
    }
}
