namespace BudDyMeal.Models;

public class AddOn
{
    public int AddOnId { get; set; }
    public int StallId { get; set; }
    public string? AppliesTo { get; set; }   // item Name, e.g. "Lemonade" (null = any item from this stall)
    public string Name { get; set; } = "";   // "Yakult", "Extra dip"
    public decimal Price { get; set; }
    public bool IsAvailable { get; set; } = true;
}