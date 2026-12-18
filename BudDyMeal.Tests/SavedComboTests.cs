
using BudDyMeal.Models;
using System.ComponentModel.DataAnnotations;

namespace BudDyMeal.Tests;

public class SavedComboTests
{
    [Test]
    public void ComboName_WhenEmpty_ShouldBeInvalid()
    {
        
        var combo = new SavedCombo
        {
            ComboName = ""
        };

        var context = new ValidationContext(combo);
        var results = new List<ValidationResult>();

        
        bool isValid = Validator.TryValidateObject(
            combo, context, results, true);

       
        Assert.That(isValid, Is.False);
        Assert.That(results.Any(r =>
            r.ErrorMessage == "Combo name is required."), Is.True);
    }

    [Test]
    public void ComboName_WhenExceeding100Characters_ShouldBeInvalid()
    {
        
        var combo = new SavedCombo
        {
            ComboName = new string('A', 101)
        };

        var context = new ValidationContext(combo);
        var results = new List<ValidationResult>();

       
        bool isValid = Validator.TryValidateObject(
            combo, context, results, true);

        
        Assert.That(isValid, Is.False);
    }

    [Test]
    public void TotalCost_WhenZero_ShouldBeInvalid()
    {
       
        var combo = new SavedCombo
        {
            ComboName = "My Meal Combo",
            TotalCost = 0
        };

        var context = new ValidationContext(combo);
        var results = new List<ValidationResult>();

        
        bool isValid = Validator.TryValidateObject(
            combo, context, results, true);

        
        Assert.That(isValid, Is.False);
    }


    [Test]
    public void ComboName_WhenValid_ShouldPass()
    {
        
        var combo = new SavedCombo
        {
            ComboName = "My Favorite Meal",
            TotalCost = 100
        };

        var context = new ValidationContext(combo);
        var results = new List<ValidationResult>();

       
        bool isValid = Validator.TryValidateObject(
            combo, context, results, true);

       
        Assert.That(isValid, Is.True);
    }

    [Test]
    public void ComboName_WhenExactly100Characters_ShouldPass()
    {
       
        var combo = new SavedCombo
        {
            ComboName = new string('A', 100),
            TotalCost = 100
        };

        var context = new ValidationContext(combo);
        var results = new List<ValidationResult>();

        
        bool isValid = Validator.TryValidateObject(
            combo, context, results, true);

        
        Assert.That(isValid, Is.True);
    }

    [Test]
    public void TotalCost_When15000_ShouldPass()
    {
        
        var combo = new SavedCombo
        {
            ComboName = "My Meal Combo",
            TotalCost = 15000
        };

        var context = new ValidationContext(combo);
        var results = new List<ValidationResult>();

        
        bool isValid = Validator.TryValidateObject(
            combo, context, results, true);

        
        Assert.That(isValid, Is.True);
    }

}

