
using BudDyMeal.Models;
using System.ComponentModel.DataAnnotations;

namespace BudDyMeal.Tests;

public class UserTests
{
    [Test]
    public void FullName_WhenEmpty_ShouldBeInvalid()
    {

        var user = new User
        {
            FullName = "",
            Email = "student@gmail.com",
            PasswordHash = "hashedpassword"
        };

        var context = new ValidationContext(user);
        var results = new List<ValidationResult>();


        bool isValid = Validator.TryValidateObject(
            user, context, results, true);


        Assert.That(isValid, Is.False);
    }

    [Test]
    public void Email_WhenInvalidFormat_ShouldBeInvalid()
    {

        var user = new User
        {
            FullName = "Student",
            Email = "invalid-email",
            PasswordHash = "hashedpassword"
        };

        var context = new ValidationContext(user);
        var results = new List<ValidationResult>();


        bool isValid = Validator.TryValidateObject(
            user, context, results, true);


        Assert.That(isValid, Is.False);
    }

    [Test]
    public void Email_WhenValidFormat_ShouldPass()
    {

        var user = new User
        {
            FullName = "Student",
            Email = "student@gmail.com",
            PasswordHash = "hashedpassword"
        };

        var context = new ValidationContext(user);
        var results = new List<ValidationResult>();


        bool isValid = Validator.TryValidateObject(
            user, context, results, true);


        Assert.That(isValid, Is.True);
    }

    [Test]
    public void PasswordHash_WhenEmpty_ShouldBeInvalid()
    {

        var user = new User
        {
            FullName = "Student",
            Email = "student@gmail.com",
            PasswordHash = ""
        };

        var context = new ValidationContext(user);
        var results = new List<ValidationResult>();


        bool isValid = Validator.TryValidateObject(
            user, context, results, true);

        Assert.That(isValid, Is.False);
    }
}
