
using System.ComponentModel.DataAnnotations;
using BudDyMeal.Models;

namespace BudDyMeal.Tests;

public class FoodItemTests
{
    private static IList<ValidationResult> ValidateModel(FoodItem item)
    {
        var results = new List<ValidationResult>();
        var context = new ValidationContext(item);

        Validator.TryValidateObject(
            item,
            context,
            results,
            validateAllProperties: true
        );

        return results;
    }

    [Test]
    public void FoodItem_WithEmptyName_ShouldBeInvalid()
    {
        var item = new FoodItem
        {
            StallId = 1,
            Name = "",
            Category = "Drink",
            Price = 25
        };

        var results = ValidateModel(item);

        Assert.That(results, Is.Not.Empty);
    }

    [Test]
    public void FoodItem_WithInvalidCategory_ShouldBeInvalid()
    {
        var item = new FoodItem
        {
            StallId = 1,
            Name = "Iced Coffee",
            Category = "Dessert",
            Price = 50
        };

        var results = ValidateModel(item);

        Assert.That(results, Is.Not.Empty);
    }

    [Test]
    public void FoodItem_WithZeroPrice_ShouldBeInvalid()
    {
        var item = new FoodItem
        {
            StallId = 1,
            Name = "Iced Coffee",
            Category = "Drink",
            Price = 0
        };

        var results = ValidateModel(item);

        Assert.That(results, Is.Not.Empty);
    }

    [Test]
    public void FoodItem_WithInvalidSize_ShouldBeInvalid()
    {
        var item = new FoodItem
        {
            StallId = 1,
            Name = "Iced Coffee",
            Category = "Drink",
            Size = "Extra Large",
            Price = 50
        };

        var results = ValidateModel(item);

        Assert.That(results, Is.Not.Empty);
    }

    [Test]
    public void FoodItem_WithValidDetails_ShouldBeValid()
    {
        var item = new FoodItem
        {
            StallId = 1,
            Name = "Iced Coffee",
            Category = "Drink",
            Size = "Medium",
            Price = 50
        };

        var results = ValidateModel(item);

        Assert.That(results, Is.Empty);
    }
}
