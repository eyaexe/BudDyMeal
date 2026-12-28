
using BudDyMeal.Controllers;
using BudDyMeal.Data;
using BudDyMeal.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace BudDyMeal.Tests;

public class FoodItemControllerTests
{
    private ApplicationDbContext CreateDatabase()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }

    private FoodItemController CreateController(
        ApplicationDbContext context)
    {
        var httpContext = new DefaultHttpContext();

        var actionContext = new ActionContext(
            httpContext,
            new Microsoft.AspNetCore.Routing.RouteData(),
            new ControllerActionDescriptor()
        );

        return new FoodItemController(context)
        {
            ControllerContext = new ControllerContext(actionContext)
        };
    }

    [Test]
    public async Task Index_ShouldReturnFoodItems()
    {
        // Arrange
        using var context = CreateDatabase();

        context.FoodItems.Add(new FoodItem
        {
            StallId = 1,
            Name = "Iced Coffee",
            Category = "Drink",
            Price = 50
        });

        await context.SaveChangesAsync();

        var controller = CreateController(context);

        // Act
        var result = await controller.Index();

        // Assert
        Assert.That(result, Is.InstanceOf<ViewResult>());

        var viewResult = (ViewResult)result;
        var items = viewResult.Model as List<FoodItem>;

        Assert.That(items, Is.Not.Null);
        Assert.That(items!.Count, Is.EqualTo(1));
        Assert.That(items[0].Name, Is.EqualTo("Iced Coffee"));
    }

    [Test]
    public async Task Details_WhenItemExists_ShouldReturnItem()
    {
        // Arrange
        using var context = CreateDatabase();

        var item = new FoodItem
        {
            StallId = 1,
            Name = "Iced Coffee",
            Category = "Drink",
            Price = 50
        };

        context.FoodItems.Add(item);
        await context.SaveChangesAsync();

        var controller = CreateController(context);

        // Act
        var result = await controller.Details(item.ItemId);

        // Assert
        Assert.That(result, Is.InstanceOf<ViewResult>());

        var viewResult = (ViewResult)result;

        Assert.That(viewResult.Model, Is.InstanceOf<FoodItem>());
        Assert.That(
            ((FoodItem)viewResult.Model!).Name,
            Is.EqualTo("Iced Coffee"));
    }

    [Test]
    public async Task Details_WhenIdIsNull_ShouldReturnNotFound()
    {
        // Arrange
        using var context = CreateDatabase();
        var controller = CreateController(context);

        // Act
        var result = await controller.Details(null);

        // Assert
        Assert.That(result, Is.InstanceOf<NotFoundResult>());
    }

    [Test]
    public async Task Details_WhenItemDoesNotExist_ShouldReturnNotFound()
    {
        // Arrange
        using var context = CreateDatabase();
        var controller = CreateController(context);

        // Act
        var result = await controller.Details(999);

        // Assert
        Assert.That(result, Is.InstanceOf<NotFoundResult>());
    }

    [Test]
    public async Task Create_WhenValid_ShouldSaveFoodItem()
    {
        // Arrange
        using var context = CreateDatabase();

        context.Stalls.Add(new Stall
        {
            StallId = 1,
            Name = "Test Stall",
            StallNumber = 1
        });

        await context.SaveChangesAsync();

        var controller = CreateController(context);

        var item = new FoodItem
        {
            StallId = 1,
            Name = "Iced Coffee",
            Category = "Drink",
            Price = 50,
            IsAvailable = true
        };

        // Act
        var result = await controller.Create(item);

        // Assert
        Assert.That(result, Is.InstanceOf<RedirectToActionResult>());

        var savedItem = await context.FoodItems.FirstOrDefaultAsync(
            f => f.Name == "Iced Coffee");

        Assert.That(savedItem, Is.Not.Null);
        Assert.That(savedItem!.Price, Is.EqualTo(50));
        Assert.That(savedItem.LastUpdated, Is.Not.EqualTo(default(DateTime)));
    }

    [Test]
    public async Task Create_WhenModelIsInvalid_ShouldReturnView()
    {
        // Arrange
        using var context = CreateDatabase();

        context.Stalls.Add(new Stall
        {
            StallId = 1,
            Name = "Test Stall",
            StallNumber = 1
        });

        await context.SaveChangesAsync();

        var controller = CreateController(context);

        controller.ModelState.AddModelError("Name", "Name is required.");

        var item = new FoodItem
        {
            StallId = 1,
            Name = "",
            Category = "Drink",
            Price = 50
        };

        // Act
        var result = await controller.Create(item);

        // Assert
        Assert.That(result, Is.InstanceOf<ViewResult>());
        Assert.That(await context.FoodItems.CountAsync(), Is.EqualTo(0));
    }

    [Test]
    public async Task Create_WhenStallDoesNotExist_ShouldRejectFoodItem()
    {
        // Arrange
        using var context = CreateDatabase();
        var controller = CreateController(context);

        var item = new FoodItem
        {
            StallId = 999,
            Name = "Iced Coffee",
            Category = "Drink",
            Price = 50
        };

        // Act
        var result = await controller.Create(item);

        // Assert
        Assert.That(result, Is.InstanceOf<ViewResult>());
        Assert.That(controller.ModelState.ContainsKey("StallId"), Is.True);
        Assert.That(await context.FoodItems.CountAsync(), Is.EqualTo(0));
    }


    [Test]
    public async Task Edit_WhenValid_ShouldUpdateFoodItem()
    {
        // Arrange
        using var context = CreateDatabase();

        context.Stalls.Add(new Stall
        {
            StallId = 1,
            Name = "Test Stall",
            StallNumber = 1
        });

        var item = new FoodItem
        {
            StallId = 1,
            Name = "Old Coffee",
            Category = "Drink",
            Price = 40
        };

        context.FoodItems.Add(item);
        await context.SaveChangesAsync();

        var controller = CreateController(context);

        var updatedItem = new FoodItem
        {
            ItemId = item.ItemId,
            StallId = 1,
            Name = "New Coffee",
            Category = "Drink",
            Price = 60,
            IsAvailable = true
        };

        // Act
        var result = await controller.Edit(item.ItemId, updatedItem);

        // Assert
        Assert.That(result, Is.InstanceOf<RedirectToActionResult>());

        var savedItem = await context.FoodItems.FindAsync(item.ItemId);

        Assert.That(savedItem!.Name, Is.EqualTo("New Coffee"));
        Assert.That(savedItem.Price, Is.EqualTo(60));
    }

    [Test]
    public async Task Edit_WhenModelIsInvalid_ShouldReturnView()
    {
        // Arrange
        using var context = CreateDatabase();

        context.Stalls.Add(new Stall
        {
            StallId = 1,
            Name = "Test Stall",
            StallNumber = 1
        });

        var item = new FoodItem
        {
            StallId = 1,
            Name = "Old Coffee",
            Category = "Drink",
            Price = 40
        };

        context.FoodItems.Add(item);
        await context.SaveChangesAsync();

        var controller = CreateController(context);
        controller.ModelState.AddModelError("Name", "Invalid name.");

        var updatedItem = new FoodItem
        {
            ItemId = item.ItemId,
            StallId = 1,
            Name = "",
            Category = "Drink",
            Price = 60
        };

        // Act
        var result = await controller.Edit(item.ItemId, updatedItem);

        // Assert
        Assert.That(result, Is.InstanceOf<ViewResult>());

        var savedItem = await context.FoodItems.FindAsync(item.ItemId);

        Assert.That(savedItem!.Name, Is.EqualTo("Old Coffee"));
        Assert.That(savedItem.Price, Is.EqualTo(40));
    }

    [Test]
    public async Task Edit_WhenIdsDoNotMatch_ShouldReturnNotFound()
    {
        // Arrange
        using var context = CreateDatabase();
        var controller = CreateController(context);

        var item = new FoodItem
        {
            ItemId = 1,
            StallId = 1,
            Name = "Coffee",
            Category = "Drink",
            Price = 50
        };

        // Act
        var result = await controller.Edit(2, item);

        // Assert
        Assert.That(result, Is.InstanceOf<NotFoundResult>());
    }

    [Test]
    public async Task Edit_WhenItemDoesNotExist_ShouldReturnNotFound()
    {
        // Arrange
        using var context = CreateDatabase();

        context.Stalls.Add(new Stall
        {
            StallId = 1,
            Name = "Test Stall",
            StallNumber = 1
        });

        await context.SaveChangesAsync();

        var controller = CreateController(context);

        var item = new FoodItem
        {
            ItemId = 999,
            StallId = 1,
            Name = "Coffee",
            Category = "Drink",
            Price = 50
        };

        // Act
        var result = await controller.Edit(999, item);

        // Assert
        Assert.That(result, Is.InstanceOf<NotFoundResult>());
    }


    [Test]
    public async Task DeleteConfirmed_WhenItemExists_ShouldDeleteFoodItem()
    {
        // Arrange
        using var context = CreateDatabase();

        var item = new FoodItem
        {
            StallId = 1,
            Name = "Iced Coffee",
            Category = "Drink",
            Price = 50
        };

        context.FoodItems.Add(item);
        await context.SaveChangesAsync();

        var controller = CreateController(context);

        // Act
        var result = await controller.DeleteConfirmed(item.ItemId);

        // Assert
        Assert.That(result, Is.InstanceOf<RedirectToActionResult>());

        var deletedItem = await context.FoodItems.FindAsync(item.ItemId);

        Assert.That(deletedItem, Is.Null);
    }

    [Test]
    public async Task DeleteConfirmed_WhenItemDoesNotExist_ShouldReturnNotFound()
    {
        // Arrange
        using var context = CreateDatabase();

        // Add an item so SeedSampleItem() does not populate sample data.
        context.FoodItems.Add(new FoodItem
        {
            StallId = 1,
            Name = "Test Coffee",
            Category = "Drink",
            Price = 50
        });

        await context.SaveChangesAsync();

        var controller = CreateController(context);

        // Act
        var result = await controller.DeleteConfirmed(999);

        // Assert
        Assert.That(result, Is.InstanceOf<NotFoundResult>());
    }

    [Test]
    public async Task DeleteConfirmed_WhenDatabaseIsEmpty_ShouldSeedSampleItems()
    {
        // Arrange
        using var context = CreateDatabase();
        var controller = CreateController(context);

        // Act
        var result = await controller.DeleteConfirmed(999999);

        // Assert
        Assert.That(result, Is.InstanceOf<NotFoundResult>());
        Assert.That(await context.FoodItems.CountAsync(), Is.GreaterThan(0));
    }


}
