
using System.ComponentModel.DataAnnotations;
using HermesExpress.Enums;

namespace HermesExpress.Models
{
    public class Delivery
    {
        public int Id { get; set; }

        public int OrderId { get; set; }

        public int? CourierId { get; set; }

        public DeliveryStatus Status { get; set; }
            = DeliveryStatus.Pending;

        public DateTime? AssignedAt { get; set; }

        public DateTime? DeliveredAt { get; set; }

        public Order Order { get; set; } = null!;

        public User? Courier { get; set; }
    }
}
