using BudDyMealApp.Models;
using Microsoft.AspNetCore.Mvc;
<<<<<<< Updated upstream
using System.Diagnostics;
=======
using Microsoft.EntityFrameworkCore;
using BudDyMeal.Data;
using BudDyMeal.Models;
>>>>>>> Stashed changes

namespace BudDyMealApp.Controllers
{
<<<<<<< Updated upstream
    public class HomeController : Controller
=======
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
>>>>>>> Stashed changes
    {
        public IActionResult Index()
        {
            return View();
        }

<<<<<<< Updated upstream
        public IActionResult Privacy()
        {
            return View();
        }
=======
    [HttpGet]
    public async Task<IActionResult> FilterMeals(decimal budget = 200, string? categories = null)
    {
        // Map frontend filter keys to database FoodItem.Category values
        var categoryMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["riceMeal"] = "Rice Meal",
            ["ulam"] = "Ulam",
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
            totalItems = matchedItems.Count,
            totalStalls = groupedStalls.Count,
            stalls = groupedStalls
        });
    }

    public IActionResult Privacy()
    {
        return View();
    }
>>>>>>> Stashed changes

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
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