
using BudDyMeal.Models;
using Microsoft.EntityFrameworkCore;

namespace BudDyMeal.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Stall> Stalls { get; set; }
    public DbSet<FoodItem> FoodItems { get; set; }
    public DbSet<AddOn> AddOns { get; set; }
    public DbSet<SavedCombo> SavedCombos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<AddOn>()
            .Property(x => x.Price)
            .HasPrecision(18, 2);

        modelBuilder.Entity<FoodItem>()
            .Property(x => x.Price)
            .HasPrecision(18, 2);

        modelBuilder.Entity<SavedCombo>()
            .Property(x => x.TotalCost)
            .HasPrecision(18, 2);
    }
}
