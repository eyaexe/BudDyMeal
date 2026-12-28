using System.Security.Claims;
using BudDyMeal.Controllers;
using BudDyMeal.Data;
using BudDyMeal.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace BudDyMeal.Tests;

public class ImprovementsTests
{
    private ApplicationDbContext CreateDatabase()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }

    private SavedComboController CreateSavedComboController(ApplicationDbContext context, int userId)
    {
        var httpContext = new DefaultHttpContext();
        httpContext.User = new ClaimsPrincipal(new ClaimsIdentity(
            new[] { new Claim(ClaimTypes.NameIdentifier, userId.ToString()) }, "Test"));

        var actionContext = new ActionContext(
            httpContext,
            new Microsoft.AspNetCore.Routing.RouteData(),
            new ControllerActionDescriptor());

        return new SavedComboController(context)
        {
            ControllerContext = new ControllerContext(actionContext)
        };
    }

    private FoodItemController CreateFoodItemController(ApplicationDbContext context)
    {
        var actionContext = new ActionContext(
            new DefaultHttpContext(),
            new Microsoft.AspNetCore.Routing.RouteData(),
            new ControllerActionDescriptor());

        return new FoodItemController(context)
        {
            ControllerContext = new ControllerContext(actionContext)
        };
    }

    // ---------- QuickSave checks ----------

    [Test]
    public async Task QuickSave_WithUnavailableItem_ShouldReturnBadRequest()
    {
        using var db = CreateDatabase();
        var item = new FoodItem { StallId = 1, Name = "Rice", Category = "Rice Meal", Price = 50, IsAvailable = false };
        db.FoodItems.Add(item);
        await db.SaveChangesAsync();

        var result = await CreateSavedComboController(db, 1).QuickSave(item.ItemId);

        Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
        Assert.That(db.SavedCombos.Count(), Is.EqualTo(0));
    }

    [Test]
    public async Task QuickSave_WithClosedStall_ShouldReturnBadRequest()
    {
        using var db = CreateDatabase();
        db.Stalls.Add(new Stall { StallId = 1, StallNumber = 3, Name = "Closed", IsOpen = false });
        var item = new FoodItem { StallId = 1, Name = "Rice", Category = "Rice Meal", Price = 50, IsAvailable = true };
        db.FoodItems.Add(item);
        await db.SaveChangesAsync();

        var result = await CreateSavedComboController(db, 1).QuickSave(item.ItemId);

        Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
        Assert.That(db.SavedCombos.Count(), Is.EqualTo(0));
    }

    // ---------- Deleting a food item keeps saved combos consistent ----------

    [Test]
    public async Task DeleteConfirmed_ShouldRemoveItemFromSavedCombosAndRecomputeTotal()
    {
        using var db = CreateDatabase();
        var a = new FoodItem { StallId = 1, Name = "A", Category = "Rice Meal", Price = 50, IsAvailable = true };
        var b = new FoodItem { StallId = 1, Name = "B", Category = "Drink", Price = 20, IsAvailable = true };
        var c = new FoodItem { StallId = 1, Name = "C", Category = "Snack", Price = 30, IsAvailable = true };
        db.FoodItems.AddRange(a, b, c);
        await db.SaveChangesAsync();

        db.SavedCombos.Add(new SavedCombo
        {
            UserId = 1,
            ComboName = "Lunch",
            SelectedItemId = $"{a.ItemId},{b.ItemId},{c.ItemId}",
            TotalCost = 100
        });
        await db.SaveChangesAsync();

        var result = await CreateFoodItemController(db).DeleteConfirmed(b.ItemId);

        Assert.That(result, Is.InstanceOf<RedirectToActionResult>());

        var combo = db.SavedCombos.Single();
        Assert.That(combo.SelectedItemId, Is.EqualTo($"{a.ItemId},{c.ItemId}"));
        Assert.That(combo.TotalCost, Is.EqualTo(80));
    }

    // ---------- Stall dropdown comes from the database ----------

    [Test]
    public async Task Create_Get_ShouldPopulateStallListFromDatabase()
    {
        using var db = CreateDatabase();
        db.Stalls.AddRange(
            new Stall { StallId = 1, StallNumber = 3, Name = "Alpha" },
            new Stall { StallId = 2, StallNumber = 6, Name = "Beta" });
        await db.SaveChangesAsync();

        var controller = CreateFoodItemController(db);
        var result = await controller.Create();

        Assert.That(result, Is.InstanceOf<ViewResult>());
        var list = (SelectList)controller.ViewBag.StallList;
        Assert.That(list.Count(), Is.EqualTo(2));
    }

    // ---------- Seeding ----------

    [Test]
    public void SeedDatabase_WithoutAdminConfig_ShouldNotCreateAdmin()
    {
        using var db = CreateDatabase();

        SampleData.SeedDatabase(db);

        Assert.That(db.Stalls.Count(), Is.EqualTo(27));
        Assert.That(db.FoodItems.Count(), Is.GreaterThan(0));
        Assert.That(db.Users.Any(u => u.Role == "Admin"), Is.False);
    }

    [Test]
    public void SeedDatabase_WithAdminConfig_ShouldCreateAdminWithHashedPassword()
    {
        using var db = CreateDatabase();
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["SeedAdmin:Email"] = "admin@test.com",
                ["SeedAdmin:Password"] = "Secret#123"
            })
            .Build();

        SampleData.SeedDatabase(db, config);

        var admin = db.Users.Single(u => u.Email == "admin@test.com");
        Assert.That(admin.Role, Is.EqualTo("Admin"));
        Assert.That(admin.PasswordHash, Is.Not.EqualTo("Secret#123"));
    }

    [Test]
    public void SeedDatabase_RunTwice_ShouldNotDuplicateData()
    {
        using var db = CreateDatabase();

        SampleData.SeedDatabase(db);
        var stallCount = db.Stalls.Count();
        var itemCount = db.FoodItems.Count();

        SampleData.SeedDatabase(db);

        Assert.That(db.Stalls.Count(), Is.EqualTo(stallCount));
        Assert.That(db.FoodItems.Count(), Is.EqualTo(itemCount));
    }
}
