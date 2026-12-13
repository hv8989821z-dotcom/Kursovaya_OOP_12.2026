using Microsoft.EntityFrameworkCore;
using BeltWarehouse.Models;

namespace BeltWarehouse.Data
{
    // контекст базы данных
    public class AppDbContext : DbContext
    {
        public DbSet<Category> Categories { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Operation> Operations { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // подключение к локальному файлу SQLite
            optionsBuilder.UseSqlite("Data Source=warehouse.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // настройка связи между категорией и продуктом
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany()
                .HasForeignKey(p => p.CategoryId);

            // настройка связи между продуктом и операцией
            modelBuilder.Entity<Operation>()
                .HasOne(o => o.Product)
                .WithMany()
                .HasForeignKey(o => o.ProductId);

            // настройка связи между поставщиком и операцией
            modelBuilder.Entity<Operation>()
                .HasOne(o => o.Supplier)
                .WithMany()
                .HasForeignKey(o => o.SupplierId);
        }
    }
}