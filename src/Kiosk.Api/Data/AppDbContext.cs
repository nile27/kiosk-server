using Kiosk.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace Kiosk.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Menu> Menus => Set<Menu>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>(e =>
        {
            e.Property(c => c.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<Menu>(e =>
        {
            e.Property(m => m.Name).HasMaxLength(50);
            e.Property(m => m.ImageUrl).HasMaxLength(500);
            e.HasOne(m => m.Category)
             .WithMany(c => c.Menus)
             .HasForeignKey(m => m.CategoryId);
        });

        modelBuilder.Entity<Order>(e =>
        {
            e.Property(o => o.BellNo).HasMaxLength(3);
            e.Property(o => o.Status).HasConversion<string>().HasMaxLength(20);
            e.HasIndex(o => new { o.BusinessDate, o.OrderNo }).IsUnique();
        });

        modelBuilder.Entity<OrderItem>(e =>
        {
            e.Property(i => i.MenuName).HasMaxLength(50);
            e.HasOne(i => i.Order)
             .WithMany(o => o.Items)
             .HasForeignKey(i => i.OrderId);
        });

        SeedData.Apply(modelBuilder);
    }
}
