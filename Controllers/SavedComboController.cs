using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using BudDyMeal.Data;
using BudDyMeal.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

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

    private async Task<List<FoodItem>> GetAvailableFoodItems()
    {
        return await _db.FoodItems.AnyAsync()
            ? await _db.FoodItems
                .OrderBy(f => f.ItemId)
                .ToListAsync()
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
                    LastUpdated = item.LastUpdated == default
                        ? DateTime.Now
                        : item.LastUpdated
                })
                .ToList();
    }

    // GET: /SavedCombo/MySavedJson
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> MySavedJson()
    {
        var userId = GetCurrentUserId();

        if (userId == null)
        {
            return Json(new { isAuthenticated = false, combos = Array.Empty<object>() });
        }

        var combos = await _db.SavedCombos
            .Where(c => c.UserId == userId.Value)
            .OrderByDescending(c => c.ComboId)
            .Select(c => new
            {
                comboId = c.ComboId,
                comboName = c.ComboName,
                totalCost = c.TotalCost,
                selectedItemId = c.SelectedItemId
            })
            .ToListAsync();

        return Json(new { isAuthenticated = true, combos });
    }
    
    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> QuickSave(int itemId)
    {
        var userId = GetCurrentUserId();

        if (userId == null)
        {
            return Unauthorized(new
            {
                redirectUrl = Url.Action("Login", "Account", new { saveItemId = itemId })
            });
        }

        var foodItem = await _db.FoodItems
            .FirstOrDefaultAsync(f => f.ItemId == itemId);

        if (foodItem == null)
        {
            return NotFound();
        }

        if (!foodItem.IsAvailable)
        {
            return BadRequest(new
            {
                success = false,
                message = "This item is currently unavailable."
            });
        }

        // Reject only when the stall exists and is closed
        var stall = await _db.Stalls.FirstOrDefaultAsync(s => s.StallId == foodItem.StallId);
        if (stall != null && !stall.IsOpen)
        {
            return BadRequest(new
            {
                success = false,
                message = "This stall is currently closed."
            });
        }

        var combo = new SavedCombo
        {
            UserId = userId.Value,
            ComboName = foodItem.DisplayName,
            SelectedItemId = foodItem.ItemId.ToString(),
            TotalCost = foodItem.Price
        };

        _db.SavedCombos.Add(combo);
        await _db.SaveChangesAsync();

        return Json(new
        {
            success = true,
            comboId = combo.ComboId,
            comboName = combo.ComboName,
            totalCost = combo.TotalCost
        });
    }
    // POST: Save an entire generated combo
    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveGeneratedCombo(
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
        var matchingItems = await _db.FoodItems
            .Where(f => ids.Contains(f.ItemId) && f.IsAvailable)
            .ToListAsync();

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

        var openStallIds = await _db.Stalls
            .Where(s => s.IsOpen)
            .Select(s => s.StallId)
            .ToListAsync();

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
            SelectedItemId = string.Join(",",
                matchingItems.Select(f => f.ItemId)),
            TotalCost = totalCost
        };

        _db.SavedCombos.Add(combo);
        await _db.SaveChangesAsync();

        return Json(new
        {
            success = true,
            comboId = combo.ComboId,
            comboName = combo.ComboName,
            totalCost = combo.TotalCost
        });
    }
    // GET: READ ALL
    public async Task<IActionResult> Index()
    {
        var userId = GetCurrentUserId();

        var objSavedComboList = await _db.SavedCombos
            .Where(c => c.UserId == userId)
            .OrderByDescending(c => c.ComboId)
            .ToListAsync();
        var allFoodItems = await GetAvailableFoodItems();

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
    public async Task<IActionResult> Create()
    {
        ViewBag.FoodItems = await GetAvailableFoodItems();
        return View(new SavedCombo());
    }

    // POST: Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SavedCombo combo, List<int>? selectedItemIds)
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

        var availableItems = await GetAvailableFoodItems();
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

        var closedStallIds = await _db.Stalls
            .Where(s => !s.IsOpen)
            .Select(s => s.StallId)
            .ToListAsync();

        if (matchingItems.Any(f => closedStallIds.Contains(f.StallId)))
        {
            ModelState.AddModelError(
                nameof(combo.SelectedItemId),
                "One or more stalls in this combo are closed."
            );
        }

        // TotalCost is not in the form; it is computed here from database prices
        ModelState.Remove(nameof(SavedCombo.TotalCost));

        if (ModelState.IsValid)
        {
            _db.SavedCombos.Add(combo);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        ViewBag.FoodItems = availableItems;
        ViewBag.SelectedIds = ids;
        return View(combo);
    }

    // get: Edit
    [HttpGet]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var userId = GetCurrentUserId();

        var combo = await _db.SavedCombos.FirstOrDefaultAsync(c =>
        c.ComboId == id && c.UserId == userId);

        if (combo == null)
        {
            return NotFound();
        }

        ViewBag.FoodItems = await GetAvailableFoodItems();
        ViewBag.SelectedIds = ParseItemIds(combo.SelectedItemId);
        return View(combo);
    }

    // POST: Edits
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, SavedCombo combo, List<int>? selectedItemIds)
    {
        if (id != combo.ComboId)
        {
            return NotFound();
        }

        var userId = GetCurrentUserId();

        var existingCombo = await _db.SavedCombos.FirstOrDefaultAsync(c =>
        c.ComboId == id && c.UserId == userId);

        if (existingCombo == null)
        {
            return NotFound();
        }

        var ids = (selectedItemIds ?? new List<int>())
            .Where(itemId => itemId > 0)
            .Distinct()
            .ToList();

        // A quick-saved single item can still be renamed
        var unchangedSingleItem = ids.Count == 1 &&
            ParseItemIds(existingCombo.SelectedItemId).SequenceEqual(ids);

        if (ids.Count < 2 && !unchangedSingleItem)
        {
            ModelState.AddModelError(
                nameof(combo.SelectedItemId),
                "A combo must contain at least two food items."
            );
        }

        var availableItems = await GetAvailableFoodItems();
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

        var closedStallIds = await _db.Stalls
            .Where(s => !s.IsOpen)
            .Select(s => s.StallId)
            .ToListAsync();

        if (matchingItems.Any(f => closedStallIds.Contains(f.StallId)))
        {
            ModelState.AddModelError(
                nameof(combo.SelectedItemId),
                "One or more stalls in this combo are closed."
            );
        }

        // TotalCost is not in the form; it is computed here from database prices
        ModelState.Remove(nameof(SavedCombo.TotalCost));
        if (ModelState.IsValid)
        {
            existingCombo.ComboName = combo.ComboName.Trim();
            existingCombo.SelectedItemId = string.Join(",", matchingItems.Select(f => f.ItemId));
            existingCombo.TotalCost = matchingItems.Sum(f => f.Price);

            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        ViewBag.FoodItems = availableItems;
        ViewBag.SelectedIds = matchingItems.Select(f => f.ItemId).ToList();
        return View(existingCombo);
    }

    // GET: Delete
    [HttpGet]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var userId = GetCurrentUserId();

        var combo = await _db.SavedCombos.FirstOrDefaultAsync(c =>
            c.ComboId == id && c.UserId == userId);

        if (combo == null)
        {
            return NotFound();
        }

        return View(combo);
    }

    // POST: Delete
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var userId = GetCurrentUserId();

        var combo = await _db.SavedCombos.FirstOrDefaultAsync(c =>
            c.ComboId == id && c.UserId == userId);

        if (combo != null)
        {
            _db.SavedCombos.Remove(combo);
            await _db.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }
}