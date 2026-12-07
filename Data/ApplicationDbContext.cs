using Microsoft.EntityFrameworkCore;
using BudDyMeal.Models;

namespace BudDyMeal.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<FoodItem> FoodItems { get; set; }
        public DbSet<SavedCombo> SavedCombos { get; set; }
    }
}