using Microsoft.EntityFrameworkCore;
using App.Data.Entities;

namespace App.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<RoleEntity> Roles { get; set; }
        public DbSet<UserEntity> Users { get; set; }
        public DbSet<CategoryEntity> Categories { get; set; }
        public DbSet<ProductEntity> Products { get; set; }
        public DbSet<ProductImageEntity> ProductImages { get; set; }
        public DbSet<ProductCommentEntity> ProductComments { get; set; }
        public DbSet<CartItemEntity> CartItems { get; set; }
        public DbSet<OrderEntity> Orders { get; set; }
        public DbSet<OrderItemEntity> OrderItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            ConfigureEntities(modelBuilder);
            SeedData(modelBuilder);
        }

        private void ConfigureEntities(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UserEntity>().HasIndex(u => u.Email).IsUnique();
            modelBuilder.Entity<ProductEntity>().Property(p => p.Price).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<OrderItemEntity>().Property(oi => oi.UnitPrice).HasColumnType("decimal(18,2)");

            // Relationships configured with OnDelete behaviors (Restrict, Cascade)
            modelBuilder.Entity<UserEntity>().HasOne(u => u.Role).WithMany(r => r.Users).HasForeignKey(u => u.RoleId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ProductEntity>().HasOne(p => p.Seller).WithMany(u => u.Products).HasForeignKey(p => p.SellerId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ProductEntity>().HasOne(p => p.Category).WithMany(c => c.Products).HasForeignKey(p => p.CategoryId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ProductImageEntity>().HasOne(pi => pi.Product).WithMany(p => p.Images).HasForeignKey(pi => pi.ProductId).OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<ProductCommentEntity>().HasOne(pc => pc.Product).WithMany(p => p.Comments).HasForeignKey(pc => pc.ProductId).OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<ProductCommentEntity>().HasOne(pc => pc.User).WithMany(u => u.Comments).HasForeignKey(pc => pc.UserId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<CartItemEntity>().HasOne(ci => ci.User).WithMany(u => u.CartItems).HasForeignKey(ci => ci.UserId).OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<CartItemEntity>().HasOne(ci => ci.Product).WithMany(p => p.CartItems).HasForeignKey(ci => ci.ProductId).OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<OrderEntity>().HasOne(o => o.User).WithMany(u => u.Orders).HasForeignKey(o => o.UserId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<OrderItemEntity>().HasOne(oi => oi.Order).WithMany(o => o.OrderItems).HasForeignKey(oi => oi.OrderId).OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<OrderItemEntity>().HasOne(oi => oi.Product).WithMany(p => p.OrderItems).HasForeignKey(oi => oi.ProductId).OnDelete(DeleteBehavior.Restrict);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<RoleEntity>().HasData(
                new RoleEntity { Id = 1, Name = "Buyer", CreatedAt = DateTime.UtcNow },
                new RoleEntity { Id = 2, Name = "Seller", CreatedAt = DateTime.UtcNow },
                new RoleEntity { Id = 3, Name = "Admin", CreatedAt = DateTime.UtcNow }
            );

            modelBuilder.Entity<UserEntity>().HasData(
                new UserEntity { Id = 1, Email = "admin@eticaret.com", FirstName = "Admin", LastName = "User", Password = BCrypt.Net.BCrypt.HashPassword("Admin123!"), RoleId = 3, Enabled = true, CreatedAt = DateTime.UtcNow },
                new UserEntity { Id = 2, Email = "buyer@eticaret.com", FirstName = "Buyer", LastName = "User", Password = BCrypt.Net.BCrypt.HashPassword("Buyer123!"), RoleId = 1, Enabled = true, CreatedAt = DateTime.UtcNow },
                new UserEntity { Id = 3, Email = "seller@eticaret.com", FirstName = "Seller", LastName = "User", Password = BCrypt.Net.BCrypt.HashPassword("Seller123!"), RoleId = 2, Enabled = true, CreatedAt = DateTime.UtcNow }
            );

            modelBuilder.Entity<CategoryEntity>().HasData(
                new CategoryEntity { Id = 1, Name = "Elektronik", Color = "#FF6B6B", IconCssClass = "fas fa-laptop", CreatedAt = DateTime.UtcNow, Description = "Elektronik ürünler" },
                new CategoryEntity { Id = 2, Name = "Giyim", Color = "#4ECDC4", IconCssClass = "fas fa-tshirt", CreatedAt = DateTime.UtcNow, Description = "Giyim ürünleri" },
                new CategoryEntity { Id = 3, Name = "Ev & Yaşam", Color = "#45B7D1", IconCssClass = "fas fa-home", CreatedAt = DateTime.UtcNow, Description = "Ev ve yaşam ürünleri" },
                new CategoryEntity { Id = 4, Name = "Spor", Color = "#96CEB4", IconCssClass = "fas fa-dumbbell", CreatedAt = DateTime.UtcNow, Description = "Spor malzemeleri" },
                new CategoryEntity { Id = 5, Name = "Kitap", Color = "#FFEAA7", IconCssClass = "fas fa-book", CreatedAt = DateTime.UtcNow, Description = "Kitaplar" },
                new CategoryEntity { Id = 6, Name = "Oyuncak", Color = "#DDA0DD", IconCssClass = "fas fa-gamepad", CreatedAt = DateTime.UtcNow, Description = "Oyuncaklar" },
                new CategoryEntity { Id = 7, Name = "Kozmetik", Color = "#FFB6C1", IconCssClass = "fas fa-spa", CreatedAt = DateTime.UtcNow, Description = "Kozmetik ürünleri" },
                new CategoryEntity { Id = 8, Name = "Otomotiv", Color = "#F0E68C", IconCssClass = "fas fa-car", CreatedAt = DateTime.UtcNow, Description = "Otomotiv ürünleri" },
                new CategoryEntity { Id = 9, Name = "Bahçe", Color = "#98FB98", IconCssClass = "fas fa-seedling", CreatedAt = DateTime.UtcNow, Description = "Bahçe ürünleri" },
                new CategoryEntity { Id = 10, Name = "Müzik", Color = "#D8BFD8", IconCssClass = "fas fa-music", CreatedAt = DateTime.UtcNow, Description = "Müzik aletleri ve aksesuarları" }
            );
        }
    }
}
