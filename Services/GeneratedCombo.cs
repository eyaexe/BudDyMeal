using BudDyMeal.Models;

namespace BudDyMeal.Services;

public class GeneratedCombo
{
    public GeneratedCombo(IReadOnlyList<FoodItem> items, bool isMixed)
    {
        Items = items;
        IsMixed = isMixed;
    }

    public IReadOnlyList<FoodItem> Items { get; }
    public bool IsMixed { get; }
    public decimal TotalCost => Items.Sum(f => f.Price);
}
