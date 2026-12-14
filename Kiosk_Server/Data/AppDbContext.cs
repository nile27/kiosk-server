using Kiosk_Server.Entities;
using Microsoft.EntityFrameworkCore;

namespace Kiosk_Server.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Menu> Menus => Set<Menu>();

    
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
        });
    }
}