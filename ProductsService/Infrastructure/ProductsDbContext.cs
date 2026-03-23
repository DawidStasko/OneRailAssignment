using Microsoft.EntityFrameworkCore;
using ProductsService.Model;

namespace ProductsService.Infrastructure;

public class ProductsDbContext(DbContextOptions<ProductsDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products { get; init; }
    public DbSet<ProcessedEvents> ProcessedEvents { get; init; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id);
            entity.Property(e => e.Name).IsRequired();
            entity.Property(e => e.Description);
            entity.Property(e => e.Price).IsRequired();
            entity.Property(e => e.Amount);
            entity.Property(e => e.CreatedAt);
            entity.Property(e => e.UpdatedAt);
        });

        modelBuilder.Entity<ProcessedEvents>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id);
        });
    }
}
