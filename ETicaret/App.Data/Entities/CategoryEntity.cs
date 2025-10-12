using System.ComponentModel.DataAnnotations;

namespace App.Data.Entities
{
    public class CategoryEntity
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        [StringLength(6, MinimumLength = 3)]
        public string Color { get; set; } = string.Empty;

        [Required]
        [StringLength(50, MinimumLength = 2)]
        public string IconCssClass { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        // Navigation properties
        public virtual ICollection<ProductEntity> Products { get; set; } = new List<ProductEntity>();
    }
}
