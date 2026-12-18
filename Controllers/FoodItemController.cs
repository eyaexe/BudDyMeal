
using BudDyMeal.Data;
using BudDyMeal.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace BudDyMeal.Controllers
{
    [Authorize(Roles = "Admin")]
    public class FoodItemController : Controller
    {
        private readonly ApplicationDbContext _context;

        public FoodItemController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: READ ALL
        public async Task<IActionResult> Index()
        {
            var items = (await GetCurrentItems())
                .OrderBy(f => f.StallId)
                .ThenBy(f => f.ItemId)
                .ThenBy(f => f.Category)
                .ToList();

            return View(items);
        }

        // GET: Details
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var foodItem = (await GetCurrentItems())
                .FirstOrDefault(m => m.ItemId == id);

            if (foodItem == null) return NotFound();

            return View(foodItem);
        }

        // GET: Create
        public IActionResult Create()
        {
            PopulateStalls();
            return View(new FoodItem { IsAvailable = true });
        }

        // POST: Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(FoodItem foodItem)
        {
            if (!await _context.Stalls.AnyAsync(s => s.StallId == foodItem.StallId))
            {
                ModelState.AddModelError("StallId", "Please select an existing stall.");
            }

            if (ModelState.IsValid)
            {
                foodItem.LastUpdated = DateTime.Now;

                _context.Add(foodItem);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            PopulateStalls(foodItem.StallId);
            return View(foodItem);
        }

        // GET: Edit
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var foodItem = (await GetCurrentItems())
                .FirstOrDefault(f => f.ItemId == id);

            if (foodItem == null) return NotFound();

            PopulateStalls(foodItem.StallId);
            return View(foodItem);
        }

        // POST: Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, FoodItem foodItem)
        {
            if (id != foodItem.ItemId)
                return NotFound();

            await SeedSampleItemAsync();

            if (!await _context.Stalls.AnyAsync(s => s.StallId == foodItem.StallId))
            {
                ModelState.AddModelError("StallId", "Please select an existing stall.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var existingItem = await _context.FoodItems.FindAsync(id);

                    if (existingItem == null)
                        return NotFound();

                    existingItem.StallId = foodItem.StallId;
                    existingItem.Name = foodItem.Name;
                    existingItem.Category = foodItem.Category;
                    existingItem.Size = foodItem.Size;
                    existingItem.Price = foodItem.Price;
                    existingItem.IsAvailable = foodItem.IsAvailable;
                    existingItem.LastUpdated = DateTime.Now;

                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await _context.FoodItems.AnyAsync(e => e.ItemId == foodItem.ItemId))
                        return NotFound();

                    throw;
                }

                return RedirectToAction(nameof(Index));
            }

            PopulateStalls(foodItem.StallId);
            return View(foodItem);
        }

        // GET: Delete
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var foodItem = (await GetCurrentItems())
                .FirstOrDefault(m => m.ItemId == id);

            if (foodItem == null)
                return NotFound();

            return View(foodItem);
        }

        // POST: Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await SeedSampleItemAsync();

            var foodItem = await _context.FoodItems.FindAsync(id);

            if (foodItem == null)
                return NotFound();

            _context.FoodItems.Remove(foodItem);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // Get current food items
        private async Task<List<FoodItem>> GetCurrentItems()
        {
            return await _context.FoodItems.AnyAsync()
                ? await _context.FoodItems
                    .OrderBy(f => f.StallId)
                    .ThenBy(f => f.ItemId)
                    .ThenBy(f => f.Category)
                    .ToListAsync()
                : SampleData.Items.Select(SampleItem).ToList();
        }

        // Seed sample food items if database is empty
        private async Task SeedSampleItemAsync()
        {
            if (!await _context.FoodItems.AnyAsync())
            {
                foreach (var sample in SampleData.Items)
                {
                    _context.FoodItems.Add(SampleItem(sample));
                }

                await _context.SaveChangesAsync();
            }
        }

        // Copy sample food item
        private static FoodItem SampleItem(FoodItem item)
        {
            return new FoodItem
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
            };
        }

        // Populate stall dropdown
        private void PopulateStalls(int? selectedStallId = null)
        {
            var stallOptions = SampleData.Stalls
                .OrderBy(s => s.StallNumber)
                .ThenBy(s => s.Name)
                .Select(s => new
                {
                    s.StallId,
                    DisplayText = $"Stall {s.StallNumber} - {s.Name}"
                })
                .ToList();

            ViewBag.StallList = new SelectList(
                stallOptions,
                "StallId",
                "DisplayText",
                selectedStallId
            );
        }
    }
}
