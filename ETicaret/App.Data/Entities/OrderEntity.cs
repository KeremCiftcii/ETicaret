using System.ComponentModel.DataAnnotations;

namespace App.Data.Entities
{
    public class OrderEntity
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        [Required]
        public string OrderCode { get; set; } = string.Empty;

        [Required]
        public string OrderNumber { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Currency)]
        public decimal TotalAmount { get; set; }

        [Required]
        [StringLength(50)]
        public string Status { get; set; } = "Pending";

        [Required]
        [StringLength(250, MinimumLength = 2)]
        public string Address { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        // Navigation properties
        public virtual UserEntity User { get; set; } = null!;
        public virtual ICollection<OrderItemEntity> OrderItems { get; set; } = new List<OrderItemEntity>();
    }
}
