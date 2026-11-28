namespace BudDyMeal.Models;

public class MealCombo
{
    public List<FoodItem> Items { get; } = new();
    public decimal Total => Items.Sum(i => i.Price);
    public IEnumerable<int> StallIds => Items.Select(i => i.StallId).Distinct();

    public override string ToString() =>
        string.Join(" + ", Items.Select(i => $"{i.DisplayName} (Stall {i.StallId})"))
        + $" = ₱{Total}";
}