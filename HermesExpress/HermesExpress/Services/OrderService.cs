using HermesExpress.Models;

namespace HermesExpress.Services
{
    public class OrderService
    {
        public decimal CalculateTotalPrice(List<OrderItem> items)
        {
            decimal total = 0;

            foreach (var item in items)
            {
                total += item.Price * item.Quantity;
            }

            return total;
        }
    }
}