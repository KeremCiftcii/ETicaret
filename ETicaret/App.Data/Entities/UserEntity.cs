using System.ComponentModel.DataAnnotations;

namespace App.Data.Entities
{
    public class UserEntity
    {
        public int Id { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(50, MinimumLength = 2)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(50, MinimumLength = 2)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [MinLength(1)]
        public string Password { get; set; } = string.Empty;

        [Required]
        [MinLength(1)]
        public string PasswordHash { get; set; } = string.Empty;

        [StringLength(20)]
        public string? Phone { get; set; }

        [StringLength(250)]
        public string? Address { get; set; }

        [StringLength(50)]
        public string? City { get; set; }

        [StringLength(50)]
        public string? Country { get; set; }

        [StringLength(10)]
        public string? PostalCode { get; set; }

        public int RoleId { get; set; }

        public bool Enabled { get; set; } = true;

        public DateTime CreatedAt { get; set; }

        // Navigation properties
        public virtual RoleEntity Role { get; set; } = null!;
        public virtual ICollection<ProductEntity> Products { get; set; } = new List<ProductEntity>();
        public virtual ICollection<OrderEntity> Orders { get; set; } = new List<OrderEntity>();
        public virtual ICollection<CartItemEntity> CartItems { get; set; } = new List<CartItemEntity>();
        public virtual ICollection<ProductCommentEntity> Comments { get; set; } = new List<ProductCommentEntity>();
    }
}
