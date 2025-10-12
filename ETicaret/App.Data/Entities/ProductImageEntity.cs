using System.ComponentModel.DataAnnotations;

namespace App.Data.Entities
{
    public class ProductImageEntity
    {
        public int Id { get; set; }

        public int ProductId { get; set; }

        [Required]
        [DataType(DataType.Url)]
        [StringLength(250, MinimumLength = 10)]
        public string Url { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        // Navigation properties
        public virtual ProductEntity Product { get; set; } = null!;
    }
}
