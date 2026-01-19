using Microsoft.EntityFrameworkCore;
using WebApplication2.Models;

namespace WebApplication2.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Product> Products => Set<Product>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    Id = 1,
                    Name = "Keyboard",
                    Price = 49.99m,
                    Stock = 100
                },
                new Product
                {
                    Id = 2,
                    Name = "Mouse",
                    Price = 19.99m,
                    Stock = 200
                },
                new Product
                {
                    Id = 3,
                    Name = "Monitor",
                    Price = 199.99m,
                    Stock = 50
                },
                new Product
                {
                    Id = 4,
                    Name = "panasonic",
                    Price = 123.12m,
                    Stock = 50
                },
                new Product
                {
                    Id = 5,
                    Name = "hairdryer",
                    Price = 199.99m,
                    Stock = 50
                }
            );
        }
    }
}
