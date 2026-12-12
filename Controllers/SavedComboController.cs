using System.Security.Claims;
using BudDyMeal.Data;
using BudDyMeal.Models;
using Microsoft.AspNetCore.Mvc;

namespace BudDyMeal.Controllers;

public class SavedComboController : Controller
{
    private readonly ApplicationDbContext _db;

    public SavedComboController(ApplicationDbContext db)
    {
        _db = db;
    }

    private int? GetCurrentUserId()
    {
        var idStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(idStr, out var id) ? id : null;
    }

    private static List<int> ParseItemIds(string? selectedItemId)
    {
        if (string.IsNullOrWhiteSpace(selectedItemId))
        {
            return new List<int>();
        }

        return selectedItemId
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(s => int.TryParse(s, out var id) ? id : 0)
            .Where(id => id > 0)
            .Distinct()
            .ToList();
    }

    private List<FoodItem> GetAvailableFoodItems()
    {
        return _db.FoodItems.Any()
            ? _db.FoodItems.OrderBy(f => f.ItemId).ToList()
            : SampleData.Items
                .OrderBy(f => f.ItemId)
                .Select(item => new FoodItem
                {
                    ItemId = item.ItemId,
                    StallId = item.StallId,
                    Name = item.Name,
                    Category = item.Category,
                    Size = item.Size,
                    Price = item.Price,
                    IsAvailable = item.IsAvailable,
                    LastUpdated = item.LastUpdated == default ? DateTime.Now : item.LastUpdated
                })
                .ToList();
    }

    // GET: /SavedCombo/MySavedJson (loads the user's saved meals into #savedMeals on Home/Index)
    [HttpGet]
    public IActionResult MySavedJson()
    {
        var userId = GetCurrentUserId();
        if (userId == null)
        {
            return Json(new { isAuthenticated = false, combos = Array.Empty<object>() });
        }

        var combos = _db.SavedCombos
            .Where(c => c.UserId == userId.Value)
            .OrderByDescending(c => c.ComboId)
            .Select(c => new
            {
                comboId = c.ComboId,
                comboName = c.ComboName,
                totalCost = c.TotalCost,
                selectedItemId = c.SelectedItemId
            })
            .ToList();

        return Json(new { isAuthenticated = true, combos });
    }

    // POST: /SavedCombo/QuickSave?itemId=123
    [HttpPost]
    public IActionResult QuickSave(int itemId)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
        {
            return Unauthorized(new { redirectUrl = Url.Action("Login", "Account", new { saveItemId = itemId }) });
        }

        var foodItem = _db.FoodItems.FirstOrDefault(f => f.ItemId == itemId);
        if (foodItem == null)
        {
            return NotFound();
        }

        var combo = new SavedCombo
        {
            UserId = userId.Value,
            ComboName = foodItem.DisplayName,
            SelectedItemId = foodItem.ItemId.ToString(),
            TotalCost = foodItem.Price
        };

        _db.SavedCombos.Add(combo);
        _db.SaveChanges();

        return Json(new { success = true, comboId = combo.ComboId, comboName = combo.ComboName, totalCost = combo.TotalCost });
    }

    // GET: READ ALL
    public IActionResult Index()
    {
        var userId = GetCurrentUserId();
        var objSavedComboList = userId.HasValue
            ? _db.SavedCombos.Where(c => c.UserId == userId.Value).ToList()
            : _db.SavedCombos.ToList();

        var allFoodItems = GetAvailableFoodItems();

        var comboItemsMap = new Dictionary<int, List<FoodItem>>();
        foreach (var combo in objSavedComboList)
        {
            var ids = ParseItemIds(combo.SelectedItemId);
            comboItemsMap[combo.ComboId] = allFoodItems
                .Where(f => ids.Contains(f.ItemId))
                .ToList();
        }

        ViewBag.ComboItemsMap = comboItemsMap;
        return View(objSavedComboList);
    }

    // GET: Create
    [HttpGet]
    public IActionResult Create()
    {
        ViewBag.FoodItems = GetAvailableFoodItems();
        return View(new SavedCombo());
    }

    // POST: Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(SavedCombo combo, List<int>? selectedItemIds)
    {
        var userId = GetCurrentUserId();
        if (userId.HasValue)
        {
            combo.UserId = userId.Value;
        }

        var ids = (selectedItemIds ?? new List<int>())
            .Where(id => id > 0)
            .Distinct()
            .ToList();

        var availableItems = GetAvailableFoodItems();
        var matchingItems = availableItems
            .Where(f => ids.Contains(f.ItemId))
            .ToList();

        combo.SelectedItemId = string.Join(",", ids);
        combo.TotalCost = matchingItems.Sum(f => f.Price);

        if (ModelState.IsValid)
        {
            _db.SavedCombos.Add(combo);
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        ViewBag.FoodItems = availableItems;
        return View(combo);
    }

    // GET: Edit
    [HttpGet]
    public IActionResult Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var combo = _db.SavedCombos.Find(id);
        if (combo == null)
        {
            return NotFound();
        }

        ViewBag.FoodItems = GetAvailableFoodItems();
        ViewBag.SelectedIds = ParseItemIds(combo.SelectedItemId);
        return View(combo);
    }

    // POST: Edit
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, SavedCombo combo, List<int>? selectedItemIds)
    {
        if (id != combo.ComboId)
        {
            return NotFound();
        }

        var existingCombo = _db.SavedCombos.Find(id);
        if (existingCombo == null)
        {
            return NotFound();
        }

        var ids = (selectedItemIds ?? new List<int>())
            .Where(itemId => itemId > 0)
            .Distinct()
            .ToList();

        var availableItems = GetAvailableFoodItems();
        var matchingItems = availableItems
            .Where(f => ids.Contains(f.ItemId))
            .ToList();

        existingCombo.ComboName = combo.ComboName;
        var userId = GetCurrentUserId();
        existingCombo.UserId = userId ?? combo.UserId;
        existingCombo.SelectedItemId = string.Join(",", ids);
        existingCombo.TotalCost = matchingItems.Sum(f => f.Price);

        if (ModelState.IsValid)
        {
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        ViewBag.FoodItems = availableItems;
        ViewBag.SelectedIds = ids;
        return View(existingCombo);
    }

    // GET: Delete
    [HttpGet]
    public IActionResult Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var combo = _db.SavedCombos.FirstOrDefault(m => m.ComboId == id);
        if (combo == null)
        {
            return NotFound();
        }

        return View(combo);
    }

    // POST: Delete
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        var combo = _db.SavedCombos.Find(id);
        if (combo != null)
        {
            _db.SavedCombos.Remove(combo);
            _db.SaveChanges();
        }

        return RedirectToAction(nameof(Index));
    }
}