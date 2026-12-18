
using BudDyMeal.Data;
using BudDyMeal.Models;
using BudDyMeal.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BudDyMeal.Controllers;

public class SearchController : Controller
{
    private readonly ApplicationDbContext _db;

    public SearchController(ApplicationDbContext db)
    {
        _db = db;
    }

    private static readonly Dictionary<string, string[]> Templates = new()
    {
        ["Full"] = new[] { "Rice Meal", "Drink" },
        ["NoDrink"] = new[] { "Rice Meal" },
        ["DishDrink"] = new[] { "Dish", "Drink" },
        ["Snack"] = new[] { "Snack", "Drink" },
        ["DrinkOnly"] = new[] { "Drink" }
    };

    [HttpGet]
    public async Task<IActionResult> Combos(
        int budget,
        ComboMode mode = ComboMode.Any,
        string type = "Full",
        bool largestOnly = true)
    {
        if (budget <= 0)
            return BadRequest("Budget must be greater than ₱0.");

        if (!Templates.TryGetValue(type, out var template))
            return BadRequest("Oops unknown combo type!");

        // Retrieve food items asynchronously
        var menu = await _db.FoodItems.ToListAsync();

        // Use sample items if the database is empty
        if (menu.Count == 0)
            menu = SampleData.Items.ToList();

        var combos = ComboGenerator.Generate(
            menu,
            budget,
            mode,
            template,
            largestOnly
        );

        return Json(new
        {
            count = combos.Count,
            combos = combos.Select(c => new
            {
                description = c.ToString(),
                total = c.Total,
                stallIds = c.StallIds,
                items = c.Items.Select(i => new
                {
                    i.ItemId,
                    i.Name,
                    i.Size,
                    i.Category,
                    i.Price,
                    i.StallId
                })
            })
        });
    }
}
