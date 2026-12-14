using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BudDyMeal.Data;
using BudDyMeal.Models;

namespace BudDyMeal.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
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

        var timer = Stopwatch.StartNew();

        var itemsQuery = _context.FoodItems
            .Where(f => f.IsAvailable && f.Price <= budget);

        if (selectedCategories.Count > 0)
        {
            itemsQuery = itemsQuery.Where(f => selectedCategories.Contains(f.Category));
        }

        var matchedItems = await itemsQuery
            .OrderBy(f => f.Price)
            .ToListAsync();
        
        Console.WriteLine($"FoodItems query: {timer.ElapsedMilliseconds} ms");
        Console.WriteLine($"Matched items: {matchedItems.Count}");

        timer.Restart();

        var stalls = await _context.Stalls
            .Where(s => s.IsOpen)
            .OrderBy(s => s.StallNumber)
            .ThenBy(s => s.StallId)
            .ToListAsync();

        Console.WriteLine($"Stalls query: {timer.ElapsedMilliseconds} ms");
        Console.WriteLine($"Matched stalls: {stalls.Count}");

        timer.Restart();    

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

        Console.WriteLine($"Grouping operation: {timer.ElapsedMilliseconds} ms");    

        return Json(new
        {
            budget,
            totalItems = matchedItems.Count,
            totalStalls = groupedStalls.Count,
            stalls = groupedStalls
        });
    }

    [HttpGet]
    [HttpGet]
    public async Task<IActionResult> GenerateCombos(
        decimal budget = 200,
        string? categories = null,
        string mode = "any")
    {
        // Validate Combo Mode
        mode = mode.ToLowerInvariant();

        if (mode != "same" && mode != "mixed" && mode != "any")
        {
            mode = "any";
        }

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

        var generatedCombos = new List<object>();
        var usedCombos = new HashSet<string>();

        // Generate one valid combo from a given item pool
        bool TryGenerateCombo(List<FoodItem> availableItems, bool requireMixed)
        {
            var categoryGroups = selectedCategories
                .Select(category => new
                {
                    Category = category,
                    Items = availableItems
                        .Where(f => f.Category == category)
                        .ToList()
                })
                .ToList();

            // Every selected category must have at least one item
            if (categoryGroups.Any(g => g.Items.Count == 0))
            {
                return false;
            }

            // A single selected category needs at least two items
            if (categoryGroups.Count == 1 &&
                categoryGroups[0].Items.Count < 2)
            {
                return false;
            }

            // Try different combinations
            for (int attempt = 0; attempt < 500; attempt++)
            {
                var selectedItems = new List<FoodItem>();

                if (categoryGroups.Count == 1)
                {
                    var items = categoryGroups[0].Items;

                    int firstIndex = Random.Shared.Next(items.Count);
                    int secondIndex = Random.Shared.Next(items.Count - 1);

                    if (secondIndex >= firstIndex)
                    {
                        secondIndex++;
                    }

                    selectedItems.Add(items[firstIndex]);
                    selectedItems.Add(items[secondIndex]);
                }
                else
                {
                    foreach (var group in categoryGroups)
                    {
                        int randomIndex = Random.Shared.Next(group.Items.Count);
                        selectedItems.Add(group.Items[randomIndex]);
                    }
                }

                // Mixed mode requires at least two different stalls
                if (requireMixed &&
                    selectedItems.Select(f => f.StallId).Distinct().Count() < 2)
                {
                    continue;
                }

                decimal totalCost = selectedItems.Sum(f => f.Price);

                if (totalCost > budget)
                {
                    continue;
                }

                // Prevent duplicate combinations
                string comboKey = string.Join(",",
                    selectedItems.Select(f => f.ItemId).OrderBy(id => id));

                if (usedCombos.Contains(comboKey))
                {
                    continue;
                }

                usedCombos.Add(comboKey);

                // Get all stalls included in this combo
                var comboStalls = selectedItems
                    .Select(f => f.StallId)
                    .Distinct()
                    .Select(stallId => stalls.First(s => s.StallId == stallId))
                    .ToList();

                generatedCombos.Add(new
                {
                    comboName = $"Combo {generatedCombos.Count + 1}",
                    comboType = requireMixed ? "Mixed Stalls" : "Same Stall",

                    stalls = comboStalls.Select(s => new
                    {
                        stallId = s.StallId,
                        stallNumber = s.StallNumber,
                        stallName = s.StallName
                    }).ToList(),

                    totalCost,

                    items = selectedItems.Select(f => new
                    {
                        itemId = f.ItemId,
                        name = f.DisplayName,
                        category = f.Category,
                        price = f.Price,
                        stallId = f.StallId
                    }).ToList()
                });

                return true;
            }

            return false;
        }

        // SAME STALL MODE
        if (mode == "same")
        {
            while (generatedCombos.Count < 5)
            {
                int previousCount = generatedCombos.Count;

                // Randomize stall order every round
                var shuffledStalls = stalls
                    .OrderBy(_ => Random.Shared.Next())
                    .ToList();

                foreach (var stall in shuffledStalls)
                {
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

                // Try one same-stall combo
                foreach (var stall in stalls)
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