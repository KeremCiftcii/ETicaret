namespace App.Models.DTO.Order
{
    public class MyOrdersResponseDto
    {
        public List<OrderDto> Orders { get; set; } = new List<OrderDto>();
    }

    public class OrderDto
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public List<OrderItemDto> Items { get; set; } = new List<OrderItemDto>();
    }

    public class OrderItemDto
    {
        public string ProductName { get; set; } = string.Empty;
        public byte Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
