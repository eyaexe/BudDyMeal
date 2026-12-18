using System.Security.Claims;
using BudDyMeal.Data;
using BudDyMeal.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BudDyMeal.Controllers;

[Authorize]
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
    [AllowAnonymous]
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

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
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

    // POST: Save an entire generated combo
    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public IActionResult SaveGeneratedCombo(
        [FromForm] string? comboName,
        [FromForm] List<int>? itemIds)
    {
        var userId = GetCurrentUserId();

        if (userId == null)
        {
            return Unauthorized(new
            {
                redirectUrl = Url.Action("Login", "Account")
            });
        }

        // Validate submitted item IDs
        var ids = (itemIds ?? new List<int>())
            .Where(id => id > 0)
            .Distinct()
            .ToList();

        if (ids.Count < 2)
        {
            return BadRequest(new
            {
                success = false,
                message = "A combo must contain at least two food items."
            });
        }

        // Retrieve valid and available food items
        var matchingItems = _db.FoodItems
            .Where(f => ids.Contains(f.ItemId) && f.IsAvailable)
            .ToList();

        if (matchingItems.Count != ids.Count)
        {
            return BadRequest(new
            {
                success = false,
                message = "Some food items are invalid or unavailable."
            });
        }

        // Make sure all participating stalls are still open
        var selectedStallIds = matchingItems
            .Select(f => f.StallId)
            .Distinct()
            .ToList();

        var openStallIds = _db.Stalls
            .Where(s => s.IsOpen)
            .Select(s => s.StallId)
            .ToList();

        if (selectedStallIds.Any(id => !openStallIds.Contains(id)))
        {
            return BadRequest(new
            {
                success = false,
                message = "One or more stalls in this combo are closed."
            });
        }

        // Prepare combo name
        var finalComboName = string.IsNullOrWhiteSpace(comboName)
            ? "Generated Combo"
            : comboName.Trim();

        if (finalComboName.Length > 100)
        {
            return BadRequest(new
            {
                success = false,
                message = "Combo name cannot exceed 100 characters."
            });
        }

        // Calculate total using database prices
        var totalCost = matchingItems.Sum(f => f.Price);

        var combo = new SavedCombo
        {
            UserId = userId.Value,
            ComboName = finalComboName,
            SelectedItemId = string.Join(",", matchingItems.Select(f => f.ItemId)),
            TotalCost = totalCost
        };

        _db.SavedCombos.Add(combo);
        _db.SaveChanges();

        return Json(new
        {
            success = true,
            comboId = combo.ComboId,
            comboName = combo.ComboName,
            totalCost = combo.TotalCost
        });
    }

    // GET: READ ALL
    public IActionResult Index()
    {
        var userId = GetCurrentUserId();

        var objSavedComboList = userId == null
            ? new List<SavedCombo>()
            : _db.SavedCombos
                .Where(c => c.UserId == userId.Value)
                .OrderByDescending(c => c.ComboId)
                .ToList();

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
        if (userId == null)
        {
            return Unauthorized();
        }

        combo.UserId = userId.Value;
        combo.ComboName = (combo.ComboName ?? string.Empty).Trim();

        var ids = (selectedItemIds ?? new List<int>())
            .Where(id => id > 0)
            .Distinct()
            .ToList();

        if (ids.Count < 2)
        {
            ModelState.AddModelError(
                nameof(combo.SelectedItemId),
                "A combo must contain at least two food items."
            );
        }

        var availableItems = GetAvailableFoodItems();
        var matchingItems = availableItems
            .Where(f => ids.Contains(f.ItemId) && f.IsAvailable)
            .ToList();

        if (matchingItems.Count != ids.Count)
        {
            ModelState.AddModelError(
                nameof(combo.SelectedItemId),
                "One or more selected food items are invalid or unavailable."
            );
        }

        combo.SelectedItemId = string.Join(",", matchingItems.Select(f => f.ItemId));
        combo.TotalCost = matchingItems.Sum(f => f.Price);

        // Clear binding errors on server-computed fields before checking ModelState
        ModelState.Remove(nameof(SavedCombo.UserId));
        ModelState.Remove(nameof(SavedCombo.SelectedItemId));
        ModelState.Remove(nameof(SavedCombo.TotalCost));

        if (ids.Count < 2)
        {
            ModelState.AddModelError(
                nameof(combo.SelectedItemId),
                "A combo must contain at least two food items."
            );
        }
        else if (matchingItems.Count != ids.Count)
        {
            ModelState.AddModelError(
                nameof(combo.SelectedItemId),
                "One or more selected food items are invalid or unavailable."
            );
        }

        if (ModelState.IsValid)
        {
            _db.SavedCombos.Add(combo);
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        ViewBag.FoodItems = availableItems;
        ViewBag.SelectedIds = ids;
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

        var userId = GetCurrentUserId();
        if (userId == null)
        {
            return Unauthorized();
        }

        var combo = _db.SavedCombos.FirstOrDefault(c =>
            c.ComboId == id && c.UserId == userId.Value);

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

        var userId = GetCurrentUserId();
        if (userId == null)
        {
            return Unauthorized();
        }

        var existingCombo = _db.SavedCombos.FirstOrDefault(c =>
            c.ComboId == id && c.UserId == userId.Value);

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
            .Where(f => ids.Contains(f.ItemId) && f.IsAvailable)
            .ToList();

        var computedSelectedIds = string.Join(",", matchingItems.Select(f => f.ItemId));
        var computedTotalCost = matchingItems.Sum(f => f.Price);

        // Clear binding errors on server-computed fields before checking ModelState
        ModelState.Remove(nameof(SavedCombo.UserId));
        ModelState.Remove(nameof(SavedCombo.SelectedItemId));
        ModelState.Remove(nameof(SavedCombo.TotalCost));

        if (ids.Count < 2)
        {
            ModelState.AddModelError(
                nameof(combo.SelectedItemId),
                "A combo must contain at least two food items."
            );
        }
        else if (matchingItems.Count != ids.Count)
        {
            ModelState.AddModelError(
                nameof(combo.SelectedItemId),
                "One or more selected food items are invalid or unavailable."
            );
        }

        if (ModelState.IsValid)
        {
            existingCombo.ComboName = (combo.ComboName ?? string.Empty).Trim();
            existingCombo.SelectedItemId = computedSelectedIds;
            existingCombo.TotalCost = computedTotalCost;

            _db.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        existingCombo.ComboName = combo.ComboName;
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

        var userId = GetCurrentUserId();
        if (userId == null)
        {
            return Unauthorized();
        }

        var combo = _db.SavedCombos.FirstOrDefault(c =>
            c.ComboId == id && c.UserId == userId.Value);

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
        var userId = GetCurrentUserId();
        if (userId == null)
        {
            return Unauthorized();
        }

        var combo = _db.SavedCombos.FirstOrDefault(c =>
            c.ComboId == id && c.UserId == userId.Value);

        if (combo != null)
        {
            _db.SavedCombos.Remove(combo);
            _db.SaveChanges();
        }

        return RedirectToAction(nameof(Index));
    }
}
