using KandyKaffe.Services.OrderAPI.Models.Dto;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KandyKaffe.Services.OrderAPI.Models
{
    public class OrderStatusHistory
    {
        [Key]
        public int OrderStatusHistoryId { get; set; }

        public int OrderHeaderId { get; set; }

        [ForeignKey("OrderHeaderId")]
        public OrderHeader? OrderHeader { get; set; }   // navigation to aggregate root

        public string? OldStatus { get; set; }
        public string? NewStatus { get; set; }

        public DateTime ChangedAt { get; set; }         // date + time of change
        public string? ChangedBy { get; set; }          // username / user id (just string, no FK to Identity service)
    }
}
