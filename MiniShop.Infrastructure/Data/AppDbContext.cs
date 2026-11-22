using Microsoft.EntityFrameworkCore;
using MiniShop.Domain.Entities;

namespace MiniShop.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)  // (2)
        : base(options)                                          // (3)
    {
    }

    public DbSet<Product> Products { get; set; } = null!;
    public DbSet<Order> Orders { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>().HasData(
            new Product { Id = Guid.Parse("11111111-1111-1111-1111-111111111111"), Name = "Klavye", Price = 750m, Stock = 20, Color = "Siyah" },
            new Product { Id = Guid.Parse("22222222-2222-2222-2222-222222222222"), Name = "Fare", Price = 350m, Stock = 50, Color = "Beyaz" },
            new Product { Id = Guid.Parse("33333333-3333-3333-3333-333333333333"), Name = "Monitör", Price = 5000m, Stock = 8, Color = null }
        );
        modelBuilder.Entity<Product>()
    .Property(p => p.Price)
    .HasPrecision(18, 2);

        modelBuilder.Entity<Order>()
    .Property(o => o.UnitPrice)
    .HasPrecision(18, 2);
        modelBuilder.Entity<Order>()
 .Property(o => o.TotalPrice)
 .HasPrecision(18, 2);
        modelBuilder.Entity<Order>()
    .HasIndex(o => o.CreatedAt)
    .IncludeProperties(o => new { o.ProductId, o.TotalPrice });
    }
}

