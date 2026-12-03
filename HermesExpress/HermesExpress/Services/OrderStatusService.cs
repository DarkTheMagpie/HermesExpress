
using HermesExpress.Enums;

namespace HermesExpress.Services
{
    public sealed class OrderStatusService
    {
        public bool CanChangeStatus(
            OrderStatus current,
            OrderStatus next)
        {
            return (current, next) switch
            {
                (OrderStatus.Pending,
                 OrderStatus.Confirmed) => true,

                (OrderStatus.Confirmed,
                 OrderStatus.Preparing) => true,

                (OrderStatus.Preparing,
                 OrderStatus.Ready) => true,

                (OrderStatus.Ready,
                 OrderStatus.Delivering) => true,

                (OrderStatus.Delivering,
                 OrderStatus.Delivered) => true,

                (OrderStatus.Pending,
                 OrderStatus.Cancelled) => true,

                (OrderStatus.Confirmed,
                 OrderStatus.Cancelled) => true,

                _ => false
            };
        }

        public string GetStatusName(OrderStatus status)
        {
            return status switch
            {
                OrderStatus.Pending => "Ожидает подтверждения",
                OrderStatus.Confirmed => "Подтверждён",
                OrderStatus.Preparing => "Готовится",
                OrderStatus.Ready => "Приготовлен",
                OrderStatus.Delivering => "В пути",
                OrderStatus.Delivered => "Доставлен",
                OrderStatus.Cancelled => "Отменён",
                _ => "Неизвестно"
            };
        }
    }
}
