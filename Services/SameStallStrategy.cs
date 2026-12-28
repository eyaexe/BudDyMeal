using BudDyMeal.Models;

namespace BudDyMeal.Services;

public class SameStallStrategy : ComboStrategyBase
{
    public override string Mode => "same";

    protected override void Fill(
        IReadOnlyList<FoodItem> items,
        IReadOnlyList<GeneratedCombo> results,
        Func<IReadOnlyList<FoodItem>, bool, bool> tryAdd)
    {
        while (results.Count < MaxCombos)
        {
            int before = results.Count;

            foreach (var pool in ShuffledStallPools(items))
            {
                if (results.Count >= MaxCombos) break;
                tryAdd(pool, false);
            }

            if (results.Count == before) break;
        }
    }
}
