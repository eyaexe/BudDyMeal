using BudDyMeal.Models;

namespace BudDyMeal.Services;

// One combo mode. Every implementation returns at most 5 unique combos,
// each within budget and covering the selected categories.
public interface IComboStrategy
{
    string Mode { get; }

    IReadOnlyList<GeneratedCombo> Generate(
        IReadOnlyList<FoodItem> items, IReadOnlyList<string> categories, decimal budget);
}
