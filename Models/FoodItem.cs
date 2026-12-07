using System.ComponentModel.DataAnnotations;

namespace BudDyMeal.Models;

public class FoodItem
{
    [Key]
    public int ItemId { get; set; }
    public int StallId { get; set; }
    public string Name { get; set; } = ""; //ex: lemonade
    public string? Size {get; set; } //small, medium, large
    public string Category { get; set; } = "";   // Rice, Ulam, Drink, Snack
    public decimal Price { get; set; }
    public bool IsAvailable { get; set; } = true;
    public DateTime LastUpdated { get; set; } = DateTime.Now;
    
    public string DisplayName => Size == null ? Name : $"{Name} ({Size})";

    public string PriceStatus => (DateTime.Now - LastUpdated).TotalDays switch
    {
        <= 14 => "Updated",
        <= 30 => "Maybe Outdated",
        _    => "Outdated"
    };
}