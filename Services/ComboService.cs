using BudDyMeal.Models;

namespace BudDyMeal.Services;

public class ComboService : IComboService
{
    private readonly Dictionary<string, IComboStrategy> _strategies;

    public ComboService(IEnumerable<IComboStrategy> strategies)
    {
        _strategies = strategies.ToDictionary(s => s.Mode, StringComparer.OrdinalIgnoreCase);
    }

    public IReadOnlyList<GeneratedCombo> Generate(
        string mode, IReadOnlyList<FoodItem> items,
        IReadOnlyList<string> categories, decimal budget)
    {
        var strategy = _strategies.GetValueOrDefault(mode) ?? _strategies["any"];
        return strategy.Generate(items, categories, budget);
    }
}
