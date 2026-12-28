using BudDyMeal.Models;

namespace BudDyMeal.Services;

public class AnyStallStrategy : ComboStrategyBase
{
    public override string Mode => "any";

    protected override void Fill(
        IReadOnlyList<FoodItem> items,
        IReadOnlyList<GeneratedCombo> results,
        Func<IReadOnlyList<FoodItem>, bool, bool> tryAdd)
    {
        int failedRounds = 0;

        while (results.Count < MaxCombos && failedRounds < 5)
        {
            int before = results.Count;

            // One same-stall combo, then one mixed-stall combo
            foreach (var pool in ShuffledStallPools(items))
            {
                if (tryAdd(pool, false)) break;
            }

            if (results.Count < MaxCombos)
                tryAdd(items, true);

            failedRounds = results.Count == before ? failedRounds + 1 : 0;
        }
    }
}
