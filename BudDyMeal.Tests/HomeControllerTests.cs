using System.Text.Json;
using BudDyMeal.Controllers;
using BudDyMeal.Data;
using BudDyMeal.Models;
<<<<<<< HEAD
using BudDyMeal.Services;
=======
>>>>>>> 89d5d245466471e07841df8c727c32c4cb2e5f76
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BudDyMeal.Tests;

public class HomeControllerTests
{
    private ApplicationDbContext CreateDatabase()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }

    private static JsonElement ToJson(IActionResult result)
    {
        Assert.That(result, Is.InstanceOf<JsonResult>());
        var json = JsonSerializer.Serialize(((JsonResult)result).Value);
        return JsonDocument.Parse(json).RootElement;
    }

    private static void AddStall(ApplicationDbContext db, int id, int number, bool isOpen = true)
    {
        db.Stalls.Add(new Stall
        {
            StallId = id,
            StallNumber = number,
            Name = $"Stall {id}",
            IsOpen = isOpen
        });
    }

    private static FoodItem Item(int stallId, string name, string category, decimal price, bool available = true)
    {
        return new FoodItem
        {
            StallId = stallId,
            Name = name,
            Category = category,
            Price = price,
            IsAvailable = available
        };
    }

<<<<<<< HEAD
    private static IComboService CreateComboService() => new ComboService(new IComboStrategy[]
    {
        new SameStallStrategy(),
        new MixedStallStrategy(),
        new AnyStallStrategy()
    });

=======
>>>>>>> 89d5d245466471e07841df8c727c32c4cb2e5f76
    // ---------- FilterMeals ----------

    [Test]
    public async Task FilterMeals_ShouldExcludeOverBudgetAndUnavailableItems()
    {
        using var db = CreateDatabase();
        AddStall(db, 1, 3);
        db.FoodItems.AddRange(
            Item(1, "Cheap Rice", "Rice Meal", 50),
            Item(1, "Pricey Rice", "Rice Meal", 150),
            Item(1, "Sold Out Rice", "Rice Meal", 40, available: false));
        await db.SaveChangesAsync();

<<<<<<< HEAD
        var controller = new HomeController(db, CreateComboService());
=======
        var controller = new HomeController(db);
>>>>>>> 89d5d245466471e07841df8c727c32c4cb2e5f76
        var json = ToJson(await controller.FilterMeals(budget: 100));

        Assert.That(json.GetProperty("totalItems").GetInt32(), Is.EqualTo(1));
        Assert.That(json.GetProperty("totalStalls").GetInt32(), Is.EqualTo(1));
    }

    [Test]
    public async Task FilterMeals_TotalItems_ShouldCountOnlyOpenStalls()
    {
        using var db = CreateDatabase();
        AddStall(db, 1, 3, isOpen: true);
        AddStall(db, 2, 6, isOpen: false);
        db.FoodItems.AddRange(
            Item(1, "Open Stall Rice", "Rice Meal", 50),
            Item(2, "Closed Stall Rice", "Rice Meal", 50));
        await db.SaveChangesAsync();

<<<<<<< HEAD
        var controller = new HomeController(db, CreateComboService());
=======
        var controller = new HomeController(db);
>>>>>>> 89d5d245466471e07841df8c727c32c4cb2e5f76
        var json = ToJson(await controller.FilterMeals(budget: 100));

        Assert.That(json.GetProperty("totalItems").GetInt32(), Is.EqualTo(1));
        Assert.That(json.GetProperty("totalStalls").GetInt32(), Is.EqualTo(1));
    }

    [Test]
    public async Task FilterMeals_WithCategoryFilter_ShouldReturnOnlyThatCategory()
    {
        using var db = CreateDatabase();
        AddStall(db, 1, 3);
        db.FoodItems.AddRange(
            Item(1, "Rice", "Rice Meal", 50),
            Item(1, "Iced Tea", "Drink", 30));
        await db.SaveChangesAsync();

<<<<<<< HEAD
        var controller = new HomeController(db, CreateComboService());
=======
        var controller = new HomeController(db);
>>>>>>> 89d5d245466471e07841df8c727c32c4cb2e5f76
        var json = ToJson(await controller.FilterMeals(budget: 100, categories: "drinks"));

        Assert.That(json.GetProperty("totalItems").GetInt32(), Is.EqualTo(1));
        var item = json.GetProperty("stalls")[0].GetProperty("items")[0];
        Assert.That(item.GetProperty("category").GetString(), Is.EqualTo("Drink"));
    }

    // ---------- GenerateCombos ----------

    private async Task<ApplicationDbContext> CreateTwoStallMenu()
    {
        var db = CreateDatabase();
        AddStall(db, 1, 3);
        AddStall(db, 2, 6);
        db.FoodItems.AddRange(
            Item(1, "Rice A", "Rice Meal", 50),
            Item(1, "Rice B", "Rice Meal", 60),
            Item(1, "Drink A", "Drink", 20),
            Item(1, "Drink B", "Drink", 25),
            Item(2, "Rice C", "Rice Meal", 55),
            Item(2, "Rice D", "Rice Meal", 65),
            Item(2, "Drink C", "Drink", 30),
            Item(2, "Drink D", "Drink", 35));
        await db.SaveChangesAsync();
        return db;
    }

    [Test]
    public async Task GenerateCombos_WithNoCategory_ShouldReturnMessageAndNoCombos()
    {
        using var db = await CreateTwoStallMenu();
<<<<<<< HEAD
        var controller = new HomeController(db, CreateComboService());
=======
        var controller = new HomeController(db);
>>>>>>> 89d5d245466471e07841df8c727c32c4cb2e5f76

        var json = ToJson(await controller.GenerateCombos(budget: 100, categories: null));

        Assert.That(json.GetProperty("totalCombos").GetInt32(), Is.EqualTo(0));
        Assert.That(json.GetProperty("message").GetString(), Does.Contain("category"));
    }

    [Test]
    public async Task GenerateCombos_WithZeroBudget_ShouldReturnNoCombos()
    {
        using var db = await CreateTwoStallMenu();
<<<<<<< HEAD
        var controller = new HomeController(db, CreateComboService());
=======
        var controller = new HomeController(db);
>>>>>>> 89d5d245466471e07841df8c727c32c4cb2e5f76

        var json = ToJson(await controller.GenerateCombos(budget: 0, categories: "riceMeal,drinks"));

        Assert.That(json.GetProperty("totalCombos").GetInt32(), Is.EqualTo(0));
    }

    [Test]
    public async Task GenerateCombos_ShouldNeverExceedBudgetAndMatchSelectedCategories()
    {
        using var db = await CreateTwoStallMenu();
<<<<<<< HEAD
        var controller = new HomeController(db, CreateComboService());
=======
        var controller = new HomeController(db);
>>>>>>> 89d5d245466471e07841df8c727c32c4cb2e5f76

        // Run several times because generation is random
        for (int run = 0; run < 20; run++)
        {
            var json = ToJson(await controller.GenerateCombos(
                budget: 90, categories: "riceMeal,drinks", mode: "any"));

            foreach (var combo in json.GetProperty("combos").EnumerateArray())
            {
                Assert.That(combo.GetProperty("totalCost").GetDecimal(), Is.LessThanOrEqualTo(90));

                var categories = combo.GetProperty("items").EnumerateArray()
                    .Select(i => i.GetProperty("category").GetString())
                    .OrderBy(c => c)
                    .ToList();

                Assert.That(categories, Is.EqualTo(new[] { "Drink", "Rice Meal" }));
            }
        }
    }

    [Test]
    public async Task GenerateCombos_SameMode_ShouldUseExactlyOneStallPerCombo()
    {
        using var db = await CreateTwoStallMenu();
<<<<<<< HEAD
        var controller = new HomeController(db, CreateComboService());
=======
        var controller = new HomeController(db);
>>>>>>> 89d5d245466471e07841df8c727c32c4cb2e5f76

        var json = ToJson(await controller.GenerateCombos(
            budget: 200, categories: "riceMeal,drinks", mode: "same"));

        Assert.That(json.GetProperty("totalCombos").GetInt32(), Is.GreaterThan(0));

        foreach (var combo in json.GetProperty("combos").EnumerateArray())
        {
            Assert.That(combo.GetProperty("stalls").GetArrayLength(), Is.EqualTo(1));
        }
    }

    [Test]
    public async Task GenerateCombos_MixedMode_ShouldUseAtLeastTwoStallsPerCombo()
    {
        using var db = await CreateTwoStallMenu();
<<<<<<< HEAD
        var controller = new HomeController(db, CreateComboService());
=======
        var controller = new HomeController(db);
>>>>>>> 89d5d245466471e07841df8c727c32c4cb2e5f76

        var json = ToJson(await controller.GenerateCombos(
            budget: 200, categories: "riceMeal,drinks", mode: "mixed"));

        Assert.That(json.GetProperty("totalCombos").GetInt32(), Is.GreaterThan(0));

        foreach (var combo in json.GetProperty("combos").EnumerateArray())
        {
            Assert.That(combo.GetProperty("stalls").GetArrayLength(), Is.GreaterThanOrEqualTo(2));
        }
    }

    [Test]
    public async Task GenerateCombos_ShouldNotReturnDuplicateCombos()
    {
        using var db = await CreateTwoStallMenu();
<<<<<<< HEAD
        var controller = new HomeController(db, CreateComboService());
=======
        var controller = new HomeController(db);
>>>>>>> 89d5d245466471e07841df8c727c32c4cb2e5f76

        var json = ToJson(await controller.GenerateCombos(
            budget: 200, categories: "riceMeal,drinks", mode: "any"));

        var keys = json.GetProperty("combos").EnumerateArray()
            .Select(c => string.Join(",", c.GetProperty("items").EnumerateArray()
                .Select(i => i.GetProperty("itemId").GetInt32())
                .OrderBy(id => id)))
            .ToList();

        Assert.That(keys.Distinct().Count(), Is.EqualTo(keys.Count));
    }

    [Test]
    public async Task GenerateCombos_ShouldSkipClosedStalls()
    {
        using var db = CreateDatabase();
        AddStall(db, 1, 3, isOpen: false);
        db.FoodItems.AddRange(
            Item(1, "Rice", "Rice Meal", 40),
            Item(1, "Drink", "Drink", 20));
        await db.SaveChangesAsync();

<<<<<<< HEAD
        var controller = new HomeController(db, CreateComboService());
=======
        var controller = new HomeController(db);
>>>>>>> 89d5d245466471e07841df8c727c32c4cb2e5f76
        var json = ToJson(await controller.GenerateCombos(
            budget: 100, categories: "riceMeal,drinks", mode: "any"));

        Assert.That(json.GetProperty("totalCombos").GetInt32(), Is.EqualTo(0));
    }
}
