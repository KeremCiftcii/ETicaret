using System.ComponentModel.DataAnnotations;

namespace App.Data.Entities
{
    public class ProductEntity
    {
        public int Id { get; set; }

        public int SellerId { get; set; }

        public int CategoryId { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Currency)]
        public decimal Price { get; set; }

        [StringLength(1000)]
        public string? Details { get; set; }

        [StringLength(1000)]
        public string? Description { get; set; }

        [Required]
        public byte StockAmount { get; set; }

        public int Stock { get; set; }

        public DateTime CreatedAt { get; set; }

        public bool Enabled { get; set; } = true;

        public bool IsActive { get; set; } = true;

        // Navigation properties
        public virtual UserEntity Seller { get; set; } = null!;
        public virtual CategoryEntity Category { get; set; } = null!;
        public virtual ICollection<ProductImageEntity> Images { get; set; } = new List<ProductImageEntity>();
        public virtual ICollection<ProductImageEntity> ProductImages { get; set; } = new List<ProductImageEntity>();
        public virtual ICollection<ProductCommentEntity> Comments { get; set; } = new List<ProductCommentEntity>();
        public virtual ICollection<CartItemEntity> CartItems { get; set; } = new List<CartItemEntity>();
        public virtual ICollection<OrderItemEntity> OrderItems { get; set; } = new List<OrderItemEntity>();
    }
}
