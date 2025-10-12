namespace App.Models.DTO.Order
{
    public class NewOrderRequestDto
    {
        public List<NewOrderItemDto> Items { get; set; } = new List<NewOrderItemDto>();
        public string DeliveryAddress { get; set; } = string.Empty;
    }

    public class NewOrderItemDto
    {
        public int ProductId { get; set; }
        public byte Quantity { get; set; }
    }
}
