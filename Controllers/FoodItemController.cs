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
        public IActionResult Index()
        {
            var items = GetCurrentItems()
                .OrderBy(f => f.StallId)
                .ThenBy(f => f.ItemId)
                .ThenBy(f => f.Category)
                .ToList();

            return View(items);
        }

        // GET: Details
        public IActionResult Details(int? id)
        {
            if (id == null) return NotFound();

            var foodItem = GetCurrentItems().FirstOrDefault(m => m.ItemId == id);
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
        public IActionResult Edit(int? id)
        {
            if (id == null) return NotFound();

            var foodItem = GetCurrentItems().FirstOrDefault(f => f.ItemId == id);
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

            SeedSampleItem();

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
        public IActionResult Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var foodItem = GetCurrentItems()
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
            SeedSampleItem();

            var foodItem = await _context.FoodItems.FindAsync(id);

            if (foodItem == null)
                return NotFound();

            _context.FoodItems.Remove(foodItem);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        private List<FoodItem> GetCurrentItems()
        {
            return _context.FoodItems.Any()
                ? _context.FoodItems.ToList()
                : SampleData.Items.Select(SampleItem).ToList();
        }

        private void SeedSampleItem()
        {
            if (!_context.FoodItems.Any())
            {
                foreach (var sample in SampleData.Items)
                {
                    _context.FoodItems.Add(SampleItem(sample));
                }
                _context.SaveChanges();
            }
        }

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
                LastUpdated = item.LastUpdated == default ? DateTime.Now : item.LastUpdated
            };
        }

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

            ViewBag.StallList = new SelectList(stallOptions, "StallId", "DisplayText", selectedStallId);
        }
    }
}