namespace HermesExpress.DTOs
{
    public class CreateOrderDto
    {
        public int UserId { get; set; }

        public string DeliveryAddress { get; set; } = string.Empty;

        public List<CreateOrderItemDto> Items { get; set; } = new();
    }

    public class CreateOrderItemDto
    {
        public int ProductId { get; set; }

        public int Quantity { get; set; }
    }
}