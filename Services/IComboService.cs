using BudDyMeal.Models;

namespace BudDyMeal.Services;

public interface IComboService
{
    IReadOnlyList<GeneratedCombo> Generate(
        string mode, IReadOnlyList<FoodItem> items,
        IReadOnlyList<string> categories, decimal budget);
}
