using BudDyMeal.Models;

namespace BudDyMeal.Services;

public abstract class ComboStrategyBase : IComboStrategy
{
    protected const int MaxCombos = 5;
    private const int MaxAttempts = 500;

    public abstract string Mode { get; }

    public IReadOnlyList<GeneratedCombo> Generate(
        IReadOnlyList<FoodItem> items, IReadOnlyList<string> categories, decimal budget)
    {
        var results = new List<GeneratedCombo>();
        var usedKeys = new HashSet<string>();

        bool TryAdd(IReadOnlyList<FoodItem> pool, bool requireMixed)
        {
            var groups = categories
                .Select(c => pool.Where(f => f.Category == c).ToList())
                .ToList();

            // Every category needs an item; a single category needs two
            if (groups.Count == 0 || groups.Any(g => g.Count == 0) ||
                (groups.Count == 1 && groups[0].Count < 2))
            {
                return false;
            }

            for (int attempt = 0; attempt < MaxAttempts; attempt++)
            {
                var selected = PickItems(groups);

                if (requireMixed && selected.Select(f => f.StallId).Distinct().Count() < 2)
                    continue;

                if (selected.Sum(f => f.Price) > budget)
                    continue;

                var key = string.Join(",", selected.Select(f => f.ItemId).OrderBy(id => id));

                if (!usedKeys.Add(key))
                    continue;

                results.Add(new GeneratedCombo(selected, requireMixed));
                return true;
            }

            return false;
        }

        Fill(items, results, TryAdd);
        return results;
    }

    // Each mode decides which item pools to draw from
    protected abstract void Fill(
        IReadOnlyList<FoodItem> items,
        IReadOnlyList<GeneratedCombo> results,
        Func<IReadOnlyList<FoodItem>, bool, bool> tryAdd);

    protected static List<List<FoodItem>> ShuffledStallPools(IReadOnlyList<FoodItem> items) =>
        items.GroupBy(f => f.StallId)
            .Select(g => g.ToList())
            .OrderBy(_ => Random.Shared.Next())
            .ToList();

    private static List<FoodItem> PickItems(List<List<FoodItem>> groups)
    {
        if (groups.Count > 1)
            return groups.Select(g => g[Random.Shared.Next(g.Count)]).ToList();

        // One category: pick two different items
        var only = groups[0];
        int first = Random.Shared.Next(only.Count);
        int second = Random.Shared.Next(only.Count - 1);
        if (second >= first) second++;

        return new List<FoodItem> { only[first], only[second] };
    }
}
