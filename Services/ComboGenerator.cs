using BudDyMeal.Models;

namespace BudDyMeal.Services;

public static class ComboGenerator
{
    public static List<MealCombo> Generate(
        List<FoodItem> menu, decimal budget, ComboMode mode, string[] template,
        bool largestSizeOnly = true)                       // new parameter
    {
        var available = menu.Where(i => i.IsAvailable).ToList();
        var results = new List<MealCombo>();

        if (mode == ComboMode.OneStall)
        {
            foreach (var group in available.GroupBy(i => i.StallId))
                results.AddRange(Build(group.ToList(), budget, template));
        }
        else
        {
            results = Build(available, budget, template);
            if (mode == ComboMode.Mixed)
                results = results.Where(c => c.StallIds.Count() >= 2).ToList();
        }

        // new: keep lang the largest size of each item combination
        if (largestSizeOnly)
        {
            results = results
                .GroupBy(c => string.Join("|", c.Items.Select(i => $"{i.StallId}:{i.Name}")))
                .Select(g => g.OrderByDescending(c => c.Total).First())
                .ToList();
        }

        return results
            .OrderBy(c => c.StallIds.Count())
            .ThenByDescending(c => c.Total)
            .ToList();
    }

    private static List<MealCombo> Build(
        List<FoodItem> items, decimal budget, string[] template)
    {
        var groups = template
            .Select(cat => items.Where(i =>
                string.Equals(i.Category, cat, StringComparison.OrdinalIgnoreCase)).ToList())
            .ToList();

        var results = new List<MealCombo>();
        if (groups.Any(g => g.Count == 0)) return results;

        Recurse(groups, 0, new List<FoodItem>(), 0m, budget, results);
        return results;
    }

    private static void Recurse(
        List<List<FoodItem>> groups, int level, List<FoodItem> current,
        decimal total, decimal budget, List<MealCombo> results)
    {
        if (level == groups.Count)
        {
            var combo = new MealCombo();
            combo.Items.AddRange(current);
            results.Add(combo);
            return;
        }

        foreach (var item in groups[level])
        {
            if (total + item.Price > budget) continue;

            current.Add(item);
            Recurse(groups, level + 1, current, total + item.Price, budget, results);
            current.RemoveAt(current.Count - 1);
        }
    }

    public static List<AddOn> SuggestAddOns(MealCombo combo, decimal budget, List<AddOn> addOns)
    {
        decimal remaining = budget - combo.Total;

        return addOns
            .Where(a => a.IsAvailable && a.Price <= remaining)
            .Where(a => combo.Items.Any(i =>
                i.StallId == a.StallId &&
                (a.AppliesTo == null || a.AppliesTo == i.Name)))
            .OrderBy(a => a.Price)
            .ToList();
    }    
    
}