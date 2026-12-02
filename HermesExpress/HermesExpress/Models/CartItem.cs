
using System.ComponentModel.DataAnnotations;

namespace HermesExpress.Models
{
    public class CartItem
    {
        public int Id { get; set; }

        public int CartId { get; set; }

        public int ProductId { get; set; }

        [Range(1, 100)]
        public int Quantity { get; set; } = 1;

        public Cart Cart { get; set; } = null!;

        public Product Product { get; set; } = null!;
    }
}
