using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BudDyMeal.Data;
using BudDyMeal.Models;
using BudDyMeal.Services;

namespace BudDyMeal.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    private readonly IComboService _comboService;

    public HomeController(ApplicationDbContext context, IComboService comboService)
    {
        _context = context;
        _comboService = comboService;
    }

    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> FilterMeals(decimal budget = 200, string? categories = null)
    {
        // Map frontend filter keys to database FoodItem.Category values
        var categoryMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["riceMeal"] = "Rice Meal",
            ["ulam"] = "Dish",
            ["snack"] = "Snack",
            ["drinks"] = "Drink"
        };

        

        var selectedCategories = new List<string>();
        if (!string.IsNullOrWhiteSpace(categories))
        {
            foreach (var raw in categories.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                if (categoryMap.TryGetValue(raw, out var mapped))
                {
                    selectedCategories.Add(mapped);
                }
            }
        }

        var itemsQuery = _context.FoodItems
            .Where(f => f.IsAvailable && f.Price <= budget);

        if (selectedCategories.Count > 0)
        {
            itemsQuery = itemsQuery.Where(f => selectedCategories.Contains(f.Category));
        }

        var matchedItems = await itemsQuery
            .OrderBy(f => f.Price)
            .ToListAsync();
        
        var stalls = await _context.Stalls
            .Where(s => s.IsOpen)
            .OrderBy(s => s.StallNumber)
            .ThenBy(s => s.StallId)
            .ToListAsync();

        var groupedStalls = stalls
            .Select(s => new
            {
                stallId = s.StallId,
                stallNumber = s.StallNumber,
                stallName = s.Name,
                isOpen = s.IsOpen,
                items = matchedItems
                    .Where(i => i.StallId == s.StallId)
                    .Select(i => new
                    {
                        itemId = i.ItemId,
                        name = i.DisplayName,
                        category = i.Category,
                        price = i.Price,
                        priceStatus = i.PriceStatus
                    })
                    .ToList()
            })
            .Where(g => g.items.Count > 0)
            .ToList();

        return Json(new
        {
            budget,
            // Count only items shown in open stalls so the number matches the cards
            totalItems = groupedStalls.Sum(g => g.items.Count),
            totalStalls = groupedStalls.Count,
            stalls = groupedStalls
        });
    }

    [HttpGet]
    public async Task<IActionResult> GenerateCombos(
        decimal budget = 200,
        string? categories = null,
        string mode = "any")
    {
        // Map frontend filter keys to database categories
        var categoryMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["riceMeal"] = "Rice Meal",
            ["ulam"] = "Dish",
            ["snack"] = "Snack",
            ["drinks"] = "Drink"
        };

        // Get selected categories
        var selectedCategories = new List<string>();

        if (!string.IsNullOrWhiteSpace(categories))
        {
            foreach (var raw in categories.Split(
                ',',
                StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                if (categoryMap.TryGetValue(raw, out var mapped))
                {
                    if (!selectedCategories.Contains(mapped))
                    {
                        selectedCategories.Add(mapped);
                    }
                }
            }
        }

        if (selectedCategories.Count == 0)
        {
            return Json(new
            {
                totalCombos = 0,
                message = "Please select at least one food category.",
                combos = new List<object>()
            });
        }

        if (budget <= 0)
        {
            return Json(new
            {
                totalCombos = 0,
                message = "Please enter a valid budget.",
                combos = new List<object>()
            });
        }

        // Get open stalls
        var stalls = await _context.Stalls
            .Where(s => s.IsOpen)
            .Select(s => new
            {
                s.StallId,
                s.StallNumber,
                StallName = s.Name
            })
            .ToListAsync();

        var openStallIds = stalls.Select(s => s.StallId).ToList();

        // Get available food items
        var foodItems = await _context.FoodItems
            .Where(f =>
                f.IsAvailable &&
                f.Price > 0 &&
                f.Price <= budget &&
                selectedCategories.Contains(f.Category) &&
                openStallIds.Contains(f.StallId))
            .ToListAsync();

        var generatedCombos = _comboService
            .Generate(mode, foodItems, selectedCategories, budget)
            .Select((combo, index) => new
            {
                comboName = $"Combo {index + 1}",
                comboType = combo.IsMixed ? "Mixed Stalls" : "Same Stall",
                stalls = combo.Items
                    .Select(f => f.StallId)
                    .Distinct()
                    .Select(id => stalls.First(s => s.StallId == id))
                    .Select(s => new
                    {
                        stallId = s.StallId,
                        stallNumber = s.StallNumber,
                        stallName = s.StallName
                    })
                    .ToList(),
                totalCost = combo.TotalCost,
                items = combo.Items.Select(f => new
                {
<<<<<<< HEAD
                    itemId = f.ItemId,
                    name = f.DisplayName,
                    category = f.Category,
                    price = f.Price,
                    stallId = f.StallId
                }).ToList()
            })
            .ToList();
=======
                    if (generatedCombos.Count >= 5)
                        break;

                    var stallItems = foodItems
                        .Where(f => f.StallId == stall.StallId)
                        .ToList();

                    // Generate only one combo from this stall per round
                    TryGenerateCombo(stallItems, false);
                }

                // Stop if no new valid combos were generated
                if (generatedCombos.Count == previousCount)
                    break;
            }
        }


        // MIXED STALLS MODE
        else if (mode == "mixed")
        {
            while (generatedCombos.Count < 5)
            {
                if (!TryGenerateCombo(foodItems, true))
                {
                    break;
                }
            }
        }

        // ANY MODE: Try to include both types
        else
        {
            int unsuccessfulRounds = 0;

            while (generatedCombos.Count < 5 && unsuccessfulRounds < 5)
            {
                int previousCount = generatedCombos.Count;

                // Try one same-stall combo (stalls shuffled so early stalls are not favored)
                foreach (var stall in stalls.OrderBy(_ => Random.Shared.Next()).ToList())
                {
                    var stallItems = foodItems
                        .Where(f => f.StallId == stall.StallId)
                        .ToList();

                    if (TryGenerateCombo(stallItems, false))
                    {
                        break;
                    }
                }

                if (generatedCombos.Count >= 5)
                {
                    break;
                }

                // Try one mixed-stall combo
                TryGenerateCombo(foodItems, true);

                if (generatedCombos.Count == previousCount)
                {
                    unsuccessfulRounds++;
                }
                else
                {
                    unsuccessfulRounds = 0;
                }
            }
        }
>>>>>>> 89d5d245466471e07841df8c727c32c4cb2e5f76

        return Json(new
        {
            totalCombos = generatedCombos.Count,

            message = generatedCombos.Count == 0
                ? "No combinations found within your budget. Try increasing your budget or changing your selected categories."
                : "Generated combos successfully.",

            combos = generatedCombos
        });
    }

    public IActionResult Privacy()
    {
        return View();
    }

    public IActionResult About()
{
    return View();
}


    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    [HttpGet]
    public async Task<IActionResult> GetAllStalls()
    {
        var stalls = await _context.Stalls
            .OrderBy(s => s.StallId)
            .Select(s => new
            {
                stallId = s.StallId,
                stallNumber = s.StallNumber,
                stallName = s.Name,
                isOpen = s.IsOpen
            })
            .ToListAsync();

        return Json(stalls);
    }



}