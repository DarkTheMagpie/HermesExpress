
namespace HermesExpress.Services
{
    public interface IDeliveryPriceStrategy
    {
        decimal Calculate(decimal orderTotal);
    }

    public class StandardDeliveryStrategy
        : IDeliveryPriceStrategy
    {
        public decimal Calculate(decimal orderTotal)
        {
            return 500m;
        }
    }

    public class FreeDeliveryStrategy
        : IDeliveryPriceStrategy
    {
        public decimal Calculate(decimal orderTotal)
        {
            return 0m;
        }
    }

    public class DeliveryPriceService
    {
        public decimal Calculate(decimal orderTotal)
        {
            IDeliveryPriceStrategy strategy;

            if (orderTotal >= 10000m)
            {
                strategy = new FreeDeliveryStrategy();
            }
            else
            {
                strategy = new StandardDeliveryStrategy();
            }

            return strategy.Calculate(orderTotal);
        }
    }
}
