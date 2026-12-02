
using System.ComponentModel.DataAnnotations;
using HermesExpress.Enums;

namespace HermesExpress.Models
{
    public class Payment
    {
        public int Id { get; set; }

        public int OrderId { get; set; }

        [Range(0, 10000000)]
        public decimal Amount { get; set; }

        public PaymentMethod Method { get; set; }

        public PaymentStatus Status { get; set; }
            = PaymentStatus.Pending;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? PaidAt { get; set; }

        public Order Order { get; set; } = null!;
    }
}
