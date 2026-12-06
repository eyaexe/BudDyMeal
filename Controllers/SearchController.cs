using BudDyMeal.Data;
using BudDyMeal.Models;
using BudDyMeal.Services;
using Microsoft.AspNetCore.Mvc;

namespace BudDyMeal.Controllers;

public class SearchController : Controller
{
    private static readonly Dictionary<string, string[]> Templates = new()
    {
        ["Full"]      = new[] { "Categories.RiceMeal", "Categories.Dish", "Categories.Drink" },
        ["NoDrink"]   = new[] { "Categories.RiceMeal"},
        ["DishDrink"] = new[] { "Categories.Dish", "Categories.Drink"},
        ["Snack"]     = new[] { "Categories.Snack", "Categories.Drink" },
        ["DrinkOnly"] = new[] { "Categories.Drink" }
    };

    [HttpGet]
    public IActionResult Combos(int budget, ComboMode mode = ComboMode.Any, string type = "Full", bool largestOnly = true)
    {
        if (budget <= 0)
            return BadRequest("Budget must be greater than ₱0.");

        if (!Templates.TryGetValue(type, out var template))
            return BadRequest("Oops unknown combo type!");

        var combos = ComboGenerator.Generate(SampleData.Items, budget, mode, template, largestOnly);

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