
using HermesExpress.Data;
using HermesExpress.Enums;
using HermesExpress.Models;
using Microsoft.EntityFrameworkCore;

namespace HermesExpress.Services
{
    public class CheckoutService
    {
        private readonly ApplicationDbContext _context;

        private readonly DeliveryPriceService _deliveryPrice;

        public CheckoutService(
            ApplicationDbContext context,
            DeliveryPriceService deliveryPrice)
        {
            _context = context;
            _deliveryPrice = deliveryPrice;
        }

        public async Task<int?> CreateOrderAsync(
            int userId,
            string address,
            PaymentMethod paymentMethod)
        {
            if (paymentMethod != PaymentMethod.Cash &&
                paymentMethod != PaymentMethod.Card)
            {
                return null;
            }

            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    System.Data.IsolationLevel.Serializable);

            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null || cart.CartItems.Count == 0)
            {
                return null;
            }

            foreach (var item in cart.CartItems)
            {
                bool available = item.Product.IsAvailable &&
                    await _context.Restaurants.AnyAsync(r =>
                        r.Id == item.Product.RestaurantId &&
                        r.IsActive);

                if (!available)
                {
                    return null;
                }
            }

            decimal subtotal = cart.CartItems.Sum(i =>
                i.Product.Price * i.Quantity);

            decimal delivery =
                _deliveryPrice.Calculate(subtotal);

            var order = new Order
            {
                UserId = userId,
                DeliveryAddress = address,
                OrderDate = DateTime.UtcNow,
                Status = OrderStatus.Pending,
                TotalPrice = subtotal + delivery
            };

            _context.Orders.Add(order);

            await _context.SaveChangesAsync();

            foreach (var item in cart.CartItems)
            {
                _context.OrderItems.Add(new OrderItem
                {
                    OrderId = order.Id,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    Price = item.Product.Price
                });
            }

            // Имитация оплаты банковской картой

            bool isCardPayment =
                paymentMethod == PaymentMethod.Card;

            _context.Payments.Add(new Payment
            {
                OrderId = order.Id,
                Amount = order.TotalPrice,
                Method = paymentMethod,

                Status = isCardPayment
                    ? PaymentStatus.Paid
                    : PaymentStatus.Pending,

                PaidAt = isCardPayment
                    ? DateTime.UtcNow
                    : null
            });

            _context.Deliveries.Add(new Delivery
            {
                OrderId = order.Id,
                Status = DeliveryStatus.Pending
            });

            _context.CartItems.RemoveRange(cart.CartItems);

            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            return order.Id;
        }
    }
}
