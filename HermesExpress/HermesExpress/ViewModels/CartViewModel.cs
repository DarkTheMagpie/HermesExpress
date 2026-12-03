
using System.ComponentModel.DataAnnotations;
using HermesExpress.Enums;

namespace HermesExpress.ViewModels
{
    public class CartItemViewModel
    {
        public int Id { get; set; }

        public int ProductId { get; set; }

        public string ProductName { get; set; } = "";

        public decimal Price { get; set; }

        public int Quantity { get; set; }

        public decimal Total => Price * Quantity;
    }

    public class CartViewModel
    {
        public List<CartItemViewModel> Items { get; set; }
            = new();

        public decimal Subtotal =>
            Items.Sum(i => i.Total);

        public decimal DeliveryPrice { get; set; }

        public decimal Total =>
            Subtotal + DeliveryPrice;
    }

    public class CheckoutViewModel
    {
        [Required(ErrorMessage = "Введите адрес доставки")]
        [StringLength(300, MinimumLength = 5)]
        [Display(Name = "Адрес доставки")]
        public string DeliveryAddress { get; set; } = "";

        [Required]
        [EnumDataType(typeof(PaymentMethod))]
        [Display(Name = "Способ оплаты")]
        public PaymentMethod PaymentMethod { get; set; }
            = PaymentMethod.Cash;
    }
}
