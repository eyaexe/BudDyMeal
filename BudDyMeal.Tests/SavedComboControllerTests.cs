using Microsoft.AspNetCore.Routing;
using System.Security.Claims;
using BudDyMeal.Controllers;
using BudDyMeal.Data;
using BudDyMeal.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.EntityFrameworkCore;

namespace BudDyMeal.Tests;

public class SavedComboControllerTests
{
    private ApplicationDbContext CreateDatabase()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }

    private SavedComboController CreateController(
        ApplicationDbContext context, int userId)
    {
        var httpContext = new DefaultHttpContext();

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString())
        };

        httpContext.User = new ClaimsPrincipal(
            new ClaimsIdentity(claims, "Test"));

        var actionContext = new ActionContext(
            httpContext,
            new Microsoft.AspNetCore.Routing.RouteData(),
            new ControllerActionDescriptor());

        return new SavedComboController(context)
        {
            ControllerContext = new ControllerContext(actionContext)
        };
    }

    private SavedCombo CreateTestCombo(int userId, string name)
    {
        return new SavedCombo
        {
            UserId = userId,
            ComboName = name,
            SelectedItemId = "1,2",
            TotalCost = 100
        };
    }

    [Test]
    public async Task Index_ShouldOnlyDisplayCurrentUsersCombos()
    {
        // Arrange
        using var context = CreateDatabase();

        context.SavedCombos.AddRange(
            CreateTestCombo(1, "My Combo"),
            CreateTestCombo(2, "Other User Combo"));

        await context.SaveChangesAsync();

        var controller = CreateController(context, 1);

        // Act
        var result = await controller.Index();

        // Assert
        Assert.That(result, Is.InstanceOf<ViewResult>());

        var viewResult = (ViewResult)result;
        var combos = viewResult.Model as List<SavedCombo>;

        Assert.That(combos, Is.Not.Null);
        Assert.That(combos!.Count, Is.EqualTo(1));
        Assert.That(combos[0].ComboName, Is.EqualTo("My Combo"));
        Assert.That(combos[0].UserId, Is.EqualTo(1));
    }

    [Test]
    public async Task Edit_WhenComboBelongsToUser_ShouldReturnView()
    {
        // Arrange
        using var context = CreateDatabase();

        var combo = CreateTestCombo(1, "My Combo");
        context.SavedCombos.Add(combo);
        await context.SaveChangesAsync();

        var controller = CreateController(context, 1);

        // Act
        var result = await controller.Edit(combo.ComboId);

        // Assert
        Assert.That(result, Is.InstanceOf<ViewResult>());
    }

    [Test]
    public async Task Edit_WhenComboBelongsToAnotherUser_ShouldReturnNotFound()
    {
        // Arrange
        using var context = CreateDatabase();

        var combo = CreateTestCombo(2, "Other User Combo");
        context.SavedCombos.Add(combo);
        await context.SaveChangesAsync();

        var controller = CreateController(context, 1);

        // Act
        var result = await controller.Edit(combo.ComboId);

        // Assert
        Assert.That(result, Is.InstanceOf<NotFoundResult>());
    }

    [Test]
    public async Task Delete_WhenComboBelongsToAnotherUser_ShouldReturnNotFound()
    {
        // Arrange
        using var context = CreateDatabase();

        var combo = CreateTestCombo(2, "Other User Combo");
        context.SavedCombos.Add(combo);
        await context.SaveChangesAsync();

        var controller = CreateController(context, 1);

        // Act
        var result = await controller.Delete(combo.ComboId);

        // Assert
        Assert.That(result, Is.InstanceOf<NotFoundResult>());
    }

    [Test]
    public async Task Create_WithValidItems_ShouldSaveComboAndRedirect()
    {
        using var context = CreateDatabase();

        var item1 = new FoodItem
        {
            StallId = 1,
            Name = "Rice",
            Category = "Rice Meal",
            Price = 30,
            IsAvailable = true
        };

        var item2 = new FoodItem
        {
            StallId = 1,
            Name = "Chicken",
            Category = "Dish",
            Price = 50,
            IsAvailable = true
        };

        context.FoodItems.AddRange(item1, item2);
        await context.SaveChangesAsync();

        var controller = CreateController(context, 1);

        var combo = new SavedCombo
        {
            ComboName = "Lunch Combo"
        };

        var result = await controller.Create(combo, new List<int>
        {
            item1.ItemId,
            item2.ItemId
        });

        Assert.That(result, Is.InstanceOf<RedirectToActionResult>());
        Assert.That(context.SavedCombos.Count(), Is.EqualTo(1));

        var savedCombo = context.SavedCombos.First();

        Assert.That(savedCombo.UserId, Is.EqualTo(1));
        Assert.That(savedCombo.ComboName, Is.EqualTo("Lunch Combo"));
        Assert.That(savedCombo.TotalCost, Is.EqualTo(80));
    }

    [Test]
    public async Task Create_WithLessThanTwoItems_ShouldReturnView()
    {
        using var context = CreateDatabase();

        var item = new FoodItem
        {
            StallId = 1,
            Name = "Rice",
            Category = "Rice Meal",
            Price = 30,
            IsAvailable = true
        };

        context.FoodItems.Add(item);
        await context.SaveChangesAsync();

        var controller = CreateController(context, 1);

        var combo = new SavedCombo
        {
            ComboName = "Incomplete Combo"
        };

        var result = await controller.Create(combo, new List<int>
        {
            item.ItemId
        });

        Assert.That(result, Is.InstanceOf<ViewResult>());
        Assert.That(controller.ModelState.IsValid, Is.False);
        Assert.That(context.SavedCombos.Count(), Is.EqualTo(0));
    }

    [Test]
    public async Task Create_WithUnavailableItem_ShouldReturnView()
    {
        using var context = CreateDatabase();

        var item1 = new FoodItem
        {
            StallId = 1,
            Name = "Rice",
            Category = "Rice Meal",
            Price = 30,
            IsAvailable = true
        };

        var item2 = new FoodItem
        {
            StallId = 1,
            Name = "Unavailable Chicken",
            Category = "Dish",
            Price = 50,
            IsAvailable = false
        };

        context.FoodItems.AddRange(item1, item2);
        await context.SaveChangesAsync();

        var controller = CreateController(context, 1);

        var combo = new SavedCombo
        {
            ComboName = "Test Combo"
        };

        var result = await controller.Create(combo, new List<int>
        {
            item1.ItemId,
            item2.ItemId
        });

        Assert.That(result, Is.InstanceOf<ViewResult>());
        Assert.That(controller.ModelState.IsValid, Is.False);
        Assert.That(context.SavedCombos.Count(), Is.EqualTo(0));
    }

    [Test]
    public async Task EditPost_WithValidItems_ShouldUpdateComboAndRedirect()
    {
        using var context = CreateDatabase();

        var item1 = new FoodItem
        {
            StallId = 1, Name = "Rice", Category = "Rice Meal",
            Price = 30, IsAvailable = true
        };

        var item2 = new FoodItem
        {
            StallId = 1, Name = "Chicken", Category = "Dish",
            Price = 50, IsAvailable = true
        };

        context.FoodItems.AddRange(item1, item2);

        var combo = CreateTestCombo(1, "Old Combo");
        context.SavedCombos.Add(combo);
        await context.SaveChangesAsync();

        var controller = CreateController(context, 1);

        var updatedCombo = new SavedCombo
        {
            ComboId = combo.ComboId,
            ComboName = "Updated Lunch"
        };

        var result = await controller.Edit(
            combo.ComboId,
            updatedCombo,
            new List<int> { item1.ItemId, item2.ItemId }
        );

        Assert.That(result, Is.InstanceOf<RedirectToActionResult>());

        var savedCombo = context.SavedCombos.First();

        Assert.That(savedCombo.ComboName, Is.EqualTo("Updated Lunch"));
        Assert.That(savedCombo.TotalCost, Is.EqualTo(80));
    }

    [Test]
    public async Task EditPost_WithLessThanTwoItems_ShouldReturnView()
    {
        using var context = CreateDatabase();

        var item = new FoodItem
        {
            StallId = 1, Name = "Rice", Category = "Rice Meal",
            Price = 30, IsAvailable = true
        };

        context.FoodItems.Add(item);

        var combo = CreateTestCombo(1, "My Combo");
        context.SavedCombos.Add(combo);
        await context.SaveChangesAsync();

        var controller = CreateController(context, 1);

        var updatedCombo = new SavedCombo
        {
            ComboId = combo.ComboId,
            ComboName = "Updated Combo"
        };

        var result = await controller.Edit(
            combo.ComboId,
            updatedCombo,
            new List<int> { item.ItemId }
        );

        Assert.That(result, Is.InstanceOf<ViewResult>());
        Assert.That(controller.ModelState.IsValid, Is.False);
        Assert.That(context.SavedCombos.First().ComboName, Is.EqualTo("My Combo"));
    }

    [Test]
    public async Task EditPost_WithUnavailableItem_ShouldReturnView()
    {
        using var context = CreateDatabase();

        var item1 = new FoodItem
        {
            StallId = 1, Name = "Rice", Category = "Rice Meal",
            Price = 30, IsAvailable = true
        };

        var item2 = new FoodItem
        {
            StallId = 1, Name = "Chicken", Category = "Dish",
            Price = 50, IsAvailable = false
        };

        context.FoodItems.AddRange(item1, item2);

        var combo = CreateTestCombo(1, "My Combo");
        context.SavedCombos.Add(combo);
        await context.SaveChangesAsync();

        var controller = CreateController(context, 1);

        var updatedCombo = new SavedCombo
        {
            ComboId = combo.ComboId,
            ComboName = "Updated Combo"
        };

        var result = await controller.Edit(
            combo.ComboId,
            updatedCombo,
            new List<int> { item1.ItemId, item2.ItemId }
        );

        Assert.That(result, Is.InstanceOf<ViewResult>());
        Assert.That(controller.ModelState.IsValid, Is.False);
        Assert.That(context.SavedCombos.First().ComboName, Is.EqualTo("My Combo"));
    }

    [Test]
    public async Task EditPost_WhenComboBelongsToAnotherUser_ShouldReturnNotFound()
    {
        using var context = CreateDatabase();

        var combo = CreateTestCombo(2, "Other User Combo");
        context.SavedCombos.Add(combo);
        await context.SaveChangesAsync();

        var controller = CreateController(context, 1);

        var updatedCombo = new SavedCombo
        {
            ComboId = combo.ComboId,
            ComboName = "Changed Name"
        };

        var result = await controller.Edit(
            combo.ComboId,
            updatedCombo,
            new List<int> { 1, 2 }
        );

        Assert.That(result, Is.InstanceOf<NotFoundResult>());
        Assert.That(context.SavedCombos.First().ComboName, Is.EqualTo("Other User Combo"));
    }

    [Test]
    public async Task DeleteConfirmed_WhenComboBelongsToUser_ShouldDeleteAndRedirect()
    {
        using var context = CreateDatabase();

        var combo = CreateTestCombo(1, "My Combo");
        context.SavedCombos.Add(combo);
        await context.SaveChangesAsync();

        var controller = CreateController(context, 1);

        var result = await controller.DeleteConfirmed(combo.ComboId);

        Assert.That(result, Is.InstanceOf<RedirectToActionResult>());
        Assert.That(context.SavedCombos.Count(), Is.EqualTo(0));
    }

    [Test]
    public async Task DeleteConfirmed_WithInvalidId_ShouldRedirectWithoutDeletingAnything()
    {
        using var context = CreateDatabase();

        var combo = CreateTestCombo(1, "My Combo");
        context.SavedCombos.Add(combo);
        await context.SaveChangesAsync();

        var controller = CreateController(context, 1);

        var result = await controller.DeleteConfirmed(999);

        Assert.That(result, Is.InstanceOf<RedirectToActionResult>());
        Assert.That(context.SavedCombos.Count(), Is.EqualTo(1));
    }

    [Test]
    public async Task DeleteConfirmed_WhenComboBelongsToAnotherUser_ShouldNotDeleteIt()
    {
        using var context = CreateDatabase();

        var combo = CreateTestCombo(2, "Other User Combo");
        context.SavedCombos.Add(combo);
        await context.SaveChangesAsync();

        var controller = CreateController(context, 1);

        var result = await controller.DeleteConfirmed(combo.ComboId);

        Assert.That(result, Is.InstanceOf<RedirectToActionResult>());
        Assert.That(context.SavedCombos.Count(), Is.EqualTo(1));
        Assert.That(context.SavedCombos.First().UserId, Is.EqualTo(2));
    }

    [Test]
    public async Task QuickSave_WithValidItem_ShouldSaveCombo()
    {
        using var context = CreateDatabase();

        var item = new FoodItem
        {
            StallId = 1,
            Name = "Chicken Rice",
            Category = "Rice Meal",
            Price = 65,
            IsAvailable = true
        };

        context.FoodItems.Add(item);
        await context.SaveChangesAsync();

        var controller = CreateController(context, 1);

        var result = await controller.QuickSave(item.ItemId);

        Assert.That(result, Is.InstanceOf<JsonResult>());
        Assert.That(context.SavedCombos.Count(), Is.EqualTo(1));

        var savedCombo = context.SavedCombos.First();

        Assert.That(savedCombo.UserId, Is.EqualTo(1));
        Assert.That(savedCombo.ComboName, Is.EqualTo("Chicken Rice"));
        Assert.That(savedCombo.TotalCost, Is.EqualTo(65));
        Assert.That(savedCombo.SelectedItemId, Is.EqualTo(item.ItemId.ToString()));
    }

    [Test]
    public async Task QuickSave_WithInvalidItemId_ShouldReturnNotFound()
    {
        using var context = CreateDatabase();

        var controller = CreateController(context, 1);

        var result = await controller.QuickSave(999);

        Assert.That(result, Is.InstanceOf<NotFoundResult>());
        Assert.That(context.SavedCombos.Count(), Is.EqualTo(0));
    }

    [Test]
    public async Task SaveGeneratedCombo_WithValidItems_ShouldSaveCombo()
    {
        using var context = CreateDatabase();

        context.Stalls.Add(new Stall
        {
            StallId = 1,
            Name = "Test Stall",
            StallNumber = 1,
            IsOpen = true
        });

        var item1 = new FoodItem
        {
            StallId = 1, Name = "Rice", Category = "Rice Meal",
            Price = 30, IsAvailable = true
        };

        var item2 = new FoodItem
        {
            StallId = 1, Name = "Chicken", Category = "Dish",
            Price = 50, IsAvailable = true
        };

        context.FoodItems.AddRange(item1, item2);
        await context.SaveChangesAsync();

        var controller = CreateController(context, 1);

        var result = await controller.SaveGeneratedCombo(
            "Lunch Combo",
            new List<int> { item1.ItemId, item2.ItemId }
        );

        Assert.That(result, Is.InstanceOf<JsonResult>());
        Assert.That(context.SavedCombos.Count(), Is.EqualTo(1));

        var savedCombo = context.SavedCombos.First();

        Assert.That(savedCombo.UserId, Is.EqualTo(1));
        Assert.That(savedCombo.ComboName, Is.EqualTo("Lunch Combo"));
        Assert.That(savedCombo.TotalCost, Is.EqualTo(80));
    }

    [Test]
    public async Task SaveGeneratedCombo_WithLessThanTwoItems_ShouldReturnBadRequest()
    {
        using var context = CreateDatabase();

        var item = new FoodItem
        {
            StallId = 1,
            Name = "Rice",
            Category = "Rice Meal",
            Price = 30,
            IsAvailable = true
        };

        context.FoodItems.Add(item);
        await context.SaveChangesAsync();

        var controller = CreateController(context, 1);

        var result = await controller.SaveGeneratedCombo(
            "Incomplete Combo",
            new List<int> { item.ItemId }
        );

        Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
        Assert.That(context.SavedCombos.Count(), Is.EqualTo(0));
    }

    [Test]
    public async Task SaveGeneratedCombo_WithUnavailableItem_ShouldReturnBadRequest()
    {
        using var context = CreateDatabase();

        context.Stalls.Add(new Stall
        {
            StallId = 1,
            Name = "Test Stall",
            StallNumber = 1,
            IsOpen = true
        });

        var item1 = new FoodItem
        {
            StallId = 1, Name = "Rice", Category = "Rice Meal",
            Price = 30, IsAvailable = true
        };

        var item2 = new FoodItem
        {
            StallId = 1, Name = "Chicken", Category = "Dish",
            Price = 50, IsAvailable = false
        };

        context.FoodItems.AddRange(item1, item2);
        await context.SaveChangesAsync();

        var controller = CreateController(context, 1);

        var result = await controller.SaveGeneratedCombo(
            "Test Combo",
            new List<int> { item1.ItemId, item2.ItemId }
        );

        Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
        Assert.That(context.SavedCombos.Count(), Is.EqualTo(0));
    }

    [Test]
    public async Task SaveGeneratedCombo_WithClosedStall_ShouldReturnBadRequest()
    {
        using var context = CreateDatabase();

        context.Stalls.Add(new Stall
        {
            StallId = 1,
            Name = "Closed Stall",
            StallNumber = 1,
            IsOpen = false
        });

        var item1 = new FoodItem
        {
            StallId = 1, Name = "Rice", Category = "Rice Meal",
            Price = 30, IsAvailable = true
        };

        var item2 = new FoodItem
        {
            StallId = 1, Name = "Chicken", Category = "Dish",
            Price = 50, IsAvailable = true
        };

        context.FoodItems.AddRange(item1, item2);
        await context.SaveChangesAsync();

        var controller = CreateController(context, 1);

        var result = await controller.SaveGeneratedCombo(
            "Test Combo",
            new List<int> { item1.ItemId, item2.ItemId }
        );

        Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
        Assert.That(context.SavedCombos.Count(), Is.EqualTo(0));
    }

    [Test]
    public async Task SaveGeneratedCombo_WithLongComboName_ShouldReturnBadRequest()
    {
        using var context = CreateDatabase();

        context.Stalls.Add(new Stall
        {
            StallId = 1,
            Name = "Test Stall",
            StallNumber = 1,
            IsOpen = true
        });

        var item1 = new FoodItem
        {
            StallId = 1, Name = "Rice", Category = "Rice Meal",
            Price = 30, IsAvailable = true
        };

        var item2 = new FoodItem
        {
            StallId = 1, Name = "Chicken", Category = "Dish",
            Price = 50, IsAvailable = true
        };

        context.FoodItems.AddRange(item1, item2);
        await context.SaveChangesAsync();

        var controller = CreateController(context, 1);

        var longName = new string('A', 101);

        var result = await controller.SaveGeneratedCombo(
            longName,
            new List<int> { item1.ItemId, item2.ItemId }
        );

        Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
        Assert.That(context.SavedCombos.Count(), Is.EqualTo(0));
    }

    [Test]
    public async Task MySavedJson_ShouldReturnOnlyCurrentUsersCombos()
    {
        using var context = CreateDatabase();

        context.SavedCombos.AddRange(
            CreateTestCombo(1, "My Combo"),
            CreateTestCombo(2, "Other User Combo")
        );

        await context.SaveChangesAsync();

        var controller = CreateController(context, 1);

        var result = await controller.MySavedJson();

        Assert.That(result, Is.InstanceOf<JsonResult>());

        var jsonResult = (JsonResult)await controller.MySavedJson();
        var json = System.Text.Json.JsonSerializer.Serialize(jsonResult.Value);

        Assert.That(json, Does.Contain("My Combo"));
        Assert.That(json, Does.Not.Contain("Other User Combo"));
        Assert.That(json, Does.Contain("\"isAuthenticated\":true"));
    }

    
    private SavedComboController CreateUnauthenticatedController(
        ApplicationDbContext context)
    {
        var httpContext = new DefaultHttpContext();

        var actionContext = new ActionContext(
            httpContext,
            new RouteData(),
            new ControllerActionDescriptor()
        );

        var controller = new SavedComboController(context)
        {
            ControllerContext = new ControllerContext(actionContext)
        };

        controller.Url = new FakeUrlHelper(actionContext);

        return controller;
    }


    [Test]
    public async Task MySavedJson_WhenUnauthenticated_ShouldReturnEmptyCombos()
    {
        using var context = CreateDatabase();

        var controller = CreateUnauthenticatedController(context);

        var result = await controller.MySavedJson();

        Assert.That(result, Is.InstanceOf<JsonResult>());

        var jsonResult = (JsonResult)await controller.MySavedJson();
        var json = System.Text.Json.JsonSerializer.Serialize(jsonResult.Value);

        Assert.That(json, Does.Contain("\"isAuthenticated\":false"));
        Assert.That(json, Does.Contain("\"combos\":[]"));
    }

    [Test]
    public async Task SaveGeneratedCombo_WhenUnauthenticated_ShouldReturnUnauthorized()
    {
        using var context = CreateDatabase();

        var controller = CreateUnauthenticatedController(context);

        var result = await controller.SaveGeneratedCombo(
            "Test Combo",
            new List<int> { 1, 2 }
        );

        Assert.That(result, Is.InstanceOf<UnauthorizedObjectResult>());
        Assert.That(context.SavedCombos.Count(), Is.EqualTo(0));
    }

    [Test]
    public async Task Create_WhenUnauthenticated_ShouldReturnUnauthorized()
    {
        using var context = CreateDatabase();

        var controller = CreateUnauthenticatedController(context);

        var combo = new SavedCombo
        {
            ComboName = "Test Combo"
        };

        var result = await controller.Create(combo, new List<int> { 1, 2 });

        Assert.That(result, Is.InstanceOf<UnauthorizedResult>());
        Assert.That(context.SavedCombos.Count(), Is.EqualTo(0));
    }

    [Test]
    public async Task EditPost_WhenIdsDoNotMatch_ShouldReturnNotFound()
    {
        using var context = CreateDatabase();

        var combo = CreateTestCombo(1, "My Combo");
        context.SavedCombos.Add(combo);
        await context.SaveChangesAsync();

        var controller = CreateController(context, 1);

        var updatedCombo = new SavedCombo
        {
            ComboId = combo.ComboId + 100,
            ComboName = "Changed Combo"
        };

        var result = await controller.Edit(
            combo.ComboId,
            updatedCombo,
            new List<int> { 1, 2 }
        );

        Assert.That(result, Is.InstanceOf<NotFoundResult>());
        Assert.That(context.SavedCombos.First().ComboName, Is.EqualTo("My Combo"));
    }


    [Test]
    public async Task QuickSave_WhenUnauthenticated_ShouldReturnUnauthorized()
    {
        using var context = CreateDatabase();

        var controller = CreateUnauthenticatedController(context);

        var result = await controller.QuickSave(1);

        Assert.That(result, Is.InstanceOf<UnauthorizedObjectResult>());

        var unauthorized = (UnauthorizedObjectResult)await controller.QuickSave(1);
        var json = System.Text.Json.JsonSerializer.Serialize(unauthorized.Value);

        Assert.That(json, Does.Contain("redirectUrl"));
        Assert.That(context.SavedCombos.Count(), Is.EqualTo(0));
    }


    [Test]
    public async Task Create_WithEmptyComboName_ShouldReturnView()
    {
        using var context = CreateDatabase();

        var item1 = new FoodItem
        {
            StallId = 1,
            Name = "Rice",
            Category = "Rice Meal",
            Price = 30,
            IsAvailable = true
        };

        var item2 = new FoodItem
        {
            StallId = 1,
            Name = "Chicken",
            Category = "Dish",
            Price = 50,
            IsAvailable = true
        };

        context.FoodItems.AddRange(item1, item2);
        await context.SaveChangesAsync();

        var controller = CreateController(context, 1);

        var combo = new SavedCombo
        {
            ComboName = ""
        };
        controller.ModelState.AddModelError(
            nameof(SavedCombo.ComboName),
            "Combo name is required."
        );
        var result = await controller.Create(
            combo,
            new List<int> { item1.ItemId, item2.ItemId }
        );

        Assert.That(result, Is.InstanceOf<ViewResult>());
        Assert.That(controller.ModelState.IsValid, Is.False);
        Assert.That(context.SavedCombos.Count(), Is.EqualTo(0));
    }

}
