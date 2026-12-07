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

    // GET: READ ALL
    public IActionResult Index()
    {
        var objSavedComboList = _db.SavedCombos.ToList();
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
        existingCombo.UserId = combo.UserId;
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