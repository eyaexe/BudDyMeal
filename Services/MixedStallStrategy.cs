using BudDyMeal.Models;

namespace BudDyMeal.Services;

public class MixedStallStrategy : ComboStrategyBase
{
    public override string Mode => "mixed";

    protected override void Fill(
        IReadOnlyList<FoodItem> items,
        IReadOnlyList<GeneratedCombo> results,
        Func<IReadOnlyList<FoodItem>, bool, bool> tryAdd)
    {
        while (results.Count < MaxCombos && tryAdd(items, true))
        {
        }
    }
}
