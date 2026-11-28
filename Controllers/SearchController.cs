using BudDyMeal.Data;
using BudDyMeal.Models;
using BudDyMeal.Services;
using Microsoft.AspNetCore.Mvc;

namespace BudDyMeal.Controllers;

public class SearchController : Controller
{
    private static readonly Dictionary<string, string[]> Templates = new()
    {
        ["Full"]      = new[] { "Rice", "Ulam", "Drink" },
        ["NoDrink"]   = new[] { "Rice", "Ulam" },
        ["Snack"]     = new[] { "Snack", "Drink" },
        ["DrinkOnly"] = new[] { "Drink" }
    };

    [HttpGet]
    public IActionResult Combos(int budget, ComboMode mode = ComboMode.Any, string type = "Full")
    {
        if (budget <= 0)
            return BadRequest("Dapat mas malaki sa 0 ang budget.");

        if (!Templates.TryGetValue(type, out var template))
            return BadRequest("Hindi kilala ang combo type.");

        var combos = ComboGenerator.Generate(SampleData.Items, budget, mode, template);

        return Json(new
        {
            count = combos.Count,
            combos = combos.Select(c => new
            {
                description = c.ToString(),
                total = c.Total,
                stallIds = c.StallIds,
                items = c.Items.Select(i => new { i.Name, i.Category, i.Price, i.StallId })
            })
        });
    }
}