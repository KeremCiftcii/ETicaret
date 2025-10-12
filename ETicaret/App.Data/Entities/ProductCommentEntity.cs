using System.ComponentModel.DataAnnotations;

namespace App.Data.Entities
{
    public class ProductCommentEntity
    {
        public int Id { get; set; }

        public int ProductId { get; set; }

        public int UserId { get; set; }

        [Required]
        [StringLength(500, MinimumLength = 2)]
        public string Text { get; set; } = string.Empty;

        [Required]
        [Range(1, 5)]
        public byte StarCount { get; set; }

        public bool IsConfirmed { get; set; } = false;

        public DateTime CreatedAt { get; set; }

        // Navigation properties
        public virtual ProductEntity Product { get; set; } = null!;
        public virtual UserEntity User { get; set; } = null!;
    }
}
