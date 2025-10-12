using System.ComponentModel.DataAnnotations;

namespace App.Data.Entities
{
    public class OrderItemEntity
    {
        public int Id { get; set; }

        public int OrderId { get; set; }

        public int ProductId { get; set; }

        [Required]
        [Range(1, byte.MaxValue)]
        public byte Quantity { get; set; }

        [Required]
        [DataType(DataType.Currency)]
        public decimal UnitPrice { get; set; }

        public DateTime CreatedAt { get; set; }

        // Navigation properties
        public virtual OrderEntity Order { get; set; } = null!;
        public virtual ProductEntity Product { get; set; } = null!;
    }
}
