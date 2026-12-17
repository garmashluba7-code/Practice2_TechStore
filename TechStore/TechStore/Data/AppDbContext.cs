using Microsoft.EntityFrameworkCore;
using TechStore.Models;

namespace TechStore.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Налаштування RowVersion для контролю одночасного редагування
            modelBuilder.Entity<Product>()
                .Property(p => p.RowVersion)
                .IsRowVersion();

            // Зв'язок товару з категорією
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // Унікальний індекс артикула
            modelBuilder.Entity<Product>()
                .HasIndex(p => p.SKU)
                .IsUnique();

            // Початкові категорії
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Ноутбуки", Description = "Портативні комп'ютери" },
                new Category { Id = 2, Name = "Монітори", Description = "Комп'ютерні монітори" },
                new Category { Id = 3, Name = "Периферія", Description = "Миші та клавіатури" }
            );

            // Початкові товари
            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "ASUS VivoBook", SKU = "ASU-0001", Price = 25000, Quantity = 3, CategoryId = 1 },
                new Product { Id = 2, Name = "HP Pavilion", SKU = "HPP-0002", Price = 28000, Quantity = 6, CategoryId = 1 },
                new Product { Id = 3, Name = "Lenovo IdeaPad", SKU = "LEN-0003", Price = 22000, Quantity = 8, CategoryId = 1 },
                new Product { Id = 4, Name = "Acer Aspire", SKU = "ACE-0004", Price = 24000, Quantity = 5, CategoryId = 1 },
                new Product { Id = 5, Name = "Samsung Monitor", SKU = "SAM-0005", Price = 7500, Quantity = 8, CategoryId = 2 },
                new Product { Id = 6, Name = "LG Monitor", SKU = "LGM-0006", Price = 8200, Quantity = 4, CategoryId = 2 },
                new Product { Id = 7, Name = "Dell Monitor", SKU = "DEL-0007", Price = 9000, Quantity = 7, CategoryId = 2 },
                new Product { Id = 8, Name = "Logitech K380", SKU = "LOG-0008", Price = 1500, Quantity = 2, CategoryId = 3 },
                new Product { Id = 9, Name = "Logitech Mouse", SKU = "MOU-0009", Price = 800, Quantity = 10, CategoryId = 3 },
                new Product { Id = 10, Name = "HyperX Keyboard", SKU = "HYP-0010", Price = 3200, Quantity = 5, CategoryId = 3 }
            );
        }
    }
}