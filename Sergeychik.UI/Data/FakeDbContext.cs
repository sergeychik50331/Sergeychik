using Microsoft.EntityFrameworkCore;

namespace Sergeychik.UI.Data;

public class FakeDbContext : DbContext
{
    public FakeDbContext(
        DbContextOptions<FakeDbContext> options)
        : base(options)
    {
    }

    public DbSet<Ingredient> Ingredients { get; set; }
        = default!;

    public DbSet<Drink> Drinks { get; set; }
        = default!;

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Ingredient>()
            .Property(i => i.StockQuantity)
            .HasPrecision(18, 2);
    }
}