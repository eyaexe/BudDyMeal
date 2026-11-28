namespace BudDyMeal.Models;

public class FoodItem
{
    public int ItemId { get; set; }
    public int StallId { get; set; }
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";   // Rice, Ulam, Drink, Snack
    public decimal Price { get; set; }
    public bool IsAvailable { get; set; } = true;
    public DateTime LastUpdated { get; set; } = DateTime.Now;

    public string PriceStatus => (DateTime.Now - LastUpdated).TotalDays switch
    {
        <= 14 => "Updated",
        <= 30 => "Maybe outdated",
        _    => "Outdated"
    };
}