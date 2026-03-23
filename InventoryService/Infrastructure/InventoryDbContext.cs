using InventoryService.Model;
using Microsoft.EntityFrameworkCore;

namespace InventoryService.Infrastructure;

public class InventoryDbContext(DbContextOptions<InventoryDbContext> options) : DbContext(options)
{
    public DbSet<InventoryItem> Inventories { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<InventoryItem>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id);
            entity.Property(x => x.ProductId);
            entity.Property(x => x.Quantity);
            entity.Property(x => x.AddedAt);
            entity.Property(x => x.AddedBy);
        });
    }
}
