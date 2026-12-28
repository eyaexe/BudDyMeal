using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using BudDyMeal.Models.ViewModels;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using BudDyMeal.Controllers;
using BudDyMeal.Data;
using BudDyMeal.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BudDyMeal.Tests;

public class AccountControllerTests
{
    private ApplicationDbContext CreateDatabase()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }


    
    private FakeAuthenticationService _fakeAuth = null!;

    private AccountController CreateController(ApplicationDbContext context)
    {
        var httpContext = new DefaultHttpContext();

        _fakeAuth = new FakeAuthenticationService();

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton<IAuthenticationService>(_fakeAuth);

        httpContext.RequestServices = services.BuildServiceProvider();

        var actionContext = new ActionContext(
            httpContext,
            new RouteData(),
            new ControllerActionDescriptor()
        );

        var controller = new AccountController(context)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = httpContext,
                RouteData = new RouteData(),
                ActionDescriptor = new ControllerActionDescriptor()
            },
            TempData = new TempDataDictionary(
                httpContext, new TestTempDataProvider())
        };
        controller.Url = new FakeUrlHelper(actionContext);

        return controller;
    }

    [Test]
    public async Task Register_WhenValid_ShouldCreateAccount()
    {
        // Arrange
        using var context = CreateDatabase();
        var controller = CreateController(context);

        string password = "StrongPass1!";

        // Act
        var result = await controller.Register(
            "Test Student",
            "student@example.com",
            password,
            password);

        // Assert
        Assert.That(result, Is.InstanceOf<RedirectToActionResult>());

        var savedUser = await context.Users
            .FirstOrDefaultAsync(u => u.Email == "student@example.com");

        Assert.That(savedUser, Is.Not.Null);
        Assert.That(savedUser!.Role, Is.EqualTo("Student"));
        Assert.That(savedUser.PasswordHash, Is.Not.EqualTo(password));

        var hasher = new PasswordHasher<User>();

        Assert.That(
            hasher.VerifyHashedPassword(
                savedUser, savedUser.PasswordHash, password),
            Is.EqualTo(PasswordVerificationResult.Success));
    }

    [Test]
    public async Task Register_WhenEmailAlreadyExists_ShouldRejectRegistration()
    {
        // Arrange
        using var context = CreateDatabase();

        context.Users.Add(new User
        {
            FullName = "Existing Student",
            Email = "student@example.com",
            PasswordHash = "existinghash",
            Role = "Student"
        });

        await context.SaveChangesAsync();

        var controller = CreateController(context);

        // Act
        var result = await controller.Register(
            "New Student",
            "student@example.com",
            "StrongPass1!",
            "StrongPass1!");

        // Assert
        Assert.That(result, Is.InstanceOf<ViewResult>());
        Assert.That(
            ((ViewResult)result).ViewData["Error"],
            Is.EqualTo("Email is already registered."));

        Assert.That(await context.Users.CountAsync(), Is.EqualTo(1));
    }

    [Test]
    public async Task Register_WhenPasswordHasNoDigit_ShouldRejectRegistration()
    {
        // Arrange
        using var context = CreateDatabase();
        var controller = CreateController(context);

        // Act
        var result = await controller.Register(
            "Test Student",
            "student@example.com",
            "StrongPass!",
            "StrongPass!");

        // Assert
        Assert.That(result, Is.InstanceOf<ViewResult>());
        Assert.That(
            ((ViewResult)result).ViewData["Error"],
            Does.Contain("Password must be at least 8 characters"));

        Assert.That(await context.Users.CountAsync(), Is.EqualTo(0));
    }

    [Test]
    public async Task Register_WhenPasswordsDoNotMatch_ShouldRejectRegistration()
    {
        // Arrange
        using var context = CreateDatabase();
        var controller = CreateController(context);

        // Act
        var result = await controller.Register(
            "Test Student",
            "student@example.com",
            "StrongPass1!",
            "DifferentPass1!");

        // Assert
        Assert.That(result, Is.InstanceOf<ViewResult>());
        Assert.That(
            ((ViewResult)result).ViewData["Error"],
            Is.EqualTo("Passwords do not match."));

        Assert.That(await context.Users.CountAsync(), Is.EqualTo(0));
    }

    [Test]
    public async Task Register_WhenPasswordIsTooShort_ShouldRejectRegistration()
    {
        // Arrange
        using var context = CreateDatabase();
        var controller = CreateController(context);

        // Act
        var result = await controller.Register(
            "Test Student",
            "student@example.com",
            "Ab1!",
            "Ab1!");

        // Assert
        Assert.That(result, Is.InstanceOf<ViewResult>());
        Assert.That(
            ((ViewResult)result).ViewData["Error"],
            Does.Contain("Password must be at least 8 characters"));

        Assert.That(await context.Users.CountAsync(), Is.EqualTo(0));
    }

    [Test]
    public async Task Login_WhenStudentCredentialsAreCorrect_ShouldRedirectToHome()
    {
        // Arrange
        using var context = CreateDatabase();

        var user = CreateTestUser("student@example.com", "Student", "Student");
        context.Users.Add(user);
        await context.SaveChangesAsync();

        var controller = CreateController(context);

        var model = new LoginViewModel
        {
            Email = "student@example.com",
            Password = "StrongPass1!"
        };

        // Act
        var result = await controller.Login(model);

        // Assert
        Assert.That(result, Is.InstanceOf<RedirectToActionResult>());

        var redirect = (RedirectToActionResult)result;
        Assert.That(redirect.ActionName, Is.EqualTo("Index"));
        Assert.That(redirect.ControllerName, Is.EqualTo("Home"));
    }

    [Test]
    public async Task Login_WhenAdminCredentialsAreCorrect_ShouldRedirectToFoodItem()
    {
        // Arrange
        using var context = CreateDatabase();

        var user = CreateTestUser("admin@example.com", "Admin", "Admin");
        context.Users.Add(user);
        await context.SaveChangesAsync();

        var controller = CreateController(context);

        var model = new LoginViewModel
        {
            Email = "admin@example.com",
            Password = "StrongPass1!"
        };

        // Act
        var result = await controller.Login(model);

        // Assert
        Assert.That(result, Is.InstanceOf<RedirectToActionResult>());

        var redirect = (RedirectToActionResult)result;
        Assert.That(redirect.ActionName, Is.EqualTo("Index"));
        Assert.That(redirect.ControllerName, Is.EqualTo("FoodItem"));
    }

    [Test]
    public async Task Login_WhenPasswordIsIncorrect_ShouldRejectLogin()
    {
        // Arrange
        using var context = CreateDatabase();

        context.Users.Add(CreateTestUser(
            "student@example.com", "Student", "Student"));

        await context.SaveChangesAsync();

        var controller = CreateController(context);

        var model = new LoginViewModel
        {
            Email = "student@example.com",
            Password = "WrongPass1!"
        };

        // Act
        var result = await controller.Login(model);

        // Assert
        Assert.That(result, Is.InstanceOf<ViewResult>());
        Assert.That(
            controller.ModelState.ContainsKey(""),
            Is.True);
        Assert.That(_fakeAuth.SignedInPrincipal, Is.Null);
    }

    [Test]
    public async Task Login_WhenEmailDoesNotExist_ShouldRejectLogin()
    {
        // Arrange
        using var context = CreateDatabase();
        var controller = CreateController(context);

        var model = new LoginViewModel
        {
            Email = "unknown@example.com",
            Password = "StrongPass1!"
        };

        // Act
        var result = await controller.Login(model);

        // Assert
        Assert.That(result, Is.InstanceOf<ViewResult>());
        Assert.That(controller.ModelState.ContainsKey(""), Is.True);
        Assert.That(_fakeAuth.SignedInPrincipal, Is.Null);
    }

    [Test]
    public async Task Login_WhenModelStateIsInvalid_ShouldReturnLoginView()
    {
        // Arrange
        using var context = CreateDatabase();
        var controller = CreateController(context);

        controller.ModelState.AddModelError("Email", "Email is required.");

        var model = new LoginViewModel();

        // Act
        var result = await controller.Login(model);

        // Assert
        Assert.That(result, Is.InstanceOf<ViewResult>());
        Assert.That(_fakeAuth.SignedInPrincipal, Is.Null);
    }

    [Test]
    public async Task Login_WhenSuccessful_ShouldCreateCorrectClaims()
    {
        // Arrange
        using var context = CreateDatabase();

        var user = CreateTestUser(
            "student@example.com", "Student", "Student");

        context.Users.Add(user);
        await context.SaveChangesAsync();

        var controller = CreateController(context);

        var model = new LoginViewModel
        {
            Email = "student@example.com",
            Password = "StrongPass1!"
        };

        // Act
        await controller.Login(model);

        // Assert
        var principal = _fakeAuth.SignedInPrincipal;

        Assert.That(principal, Is.Not.Null);
        Assert.That(
            principal!.FindFirst(ClaimTypes.NameIdentifier)?.Value,
            Is.EqualTo(user.Id.ToString()));

        Assert.That(
            principal.FindFirst(ClaimTypes.Name)?.Value,
            Is.EqualTo("Student"));

        Assert.That(
            principal.FindFirst(ClaimTypes.Email)?.Value,
            Is.EqualTo("student@example.com"));

        Assert.That(
            principal.FindFirst(ClaimTypes.Role)?.Value,
            Is.EqualTo("Student"));
    }

    private User CreateTestUser(string email, string fullName, string role)
    {
        var user = new User
        {
            FullName = fullName,
            Email = email,
            Role = role
        };

        var hasher = new PasswordHasher<User>();

        user.PasswordHash = hasher.HashPassword(
            user, "StrongPass1!");

        return user;
    }

}

public class TestTempDataProvider : ITempDataProvider
{
    public IDictionary<string, object> LoadTempData(HttpContext context)
    {
        return new Dictionary<string, object>();
    }

    public void SaveTempData(
        HttpContext context,
        IDictionary<string, object> values)
    {
    }
}

public class FakeAuthenticationService : IAuthenticationService
{
    public ClaimsPrincipal? SignedInPrincipal { get; private set; }

    public Task<AuthenticateResult> AuthenticateAsync(
        HttpContext context, string? scheme)
    {
        return Task.FromResult(AuthenticateResult.NoResult());
    }

    public Task ChallengeAsync(
        HttpContext context,
        string? scheme,
        AuthenticationProperties? properties)
    {
        return Task.CompletedTask;
    }

    public Task ForbidAsync(
        HttpContext context,
        string? scheme,
        AuthenticationProperties? properties)
    {
        return Task.CompletedTask;
    }

    public Task SignInAsync(
        HttpContext context,
        string? scheme,
        ClaimsPrincipal principal,
        AuthenticationProperties? properties)
    {
        SignedInPrincipal = principal;
        return Task.CompletedTask;
    }

    public Task SignOutAsync(
        HttpContext context,
        string? scheme,
        AuthenticationProperties? properties)
    {
        SignedInPrincipal = null;
        return Task.CompletedTask;
    }
}
public class FakeUrlHelper : IUrlHelper
{
    public ActionContext ActionContext { get; }

    public FakeUrlHelper(ActionContext actionContext)
    {
        ActionContext = actionContext;
    }

    public string? Action(UrlActionContext actionContext)
    {
        return $"/{actionContext.Controller}/{actionContext.Action}";
    }

    public string? Content(string? contentPath)
    {
        return contentPath;
    }

    public bool IsLocalUrl(string? url)
    {
        return url != null && url.StartsWith("/");
    }

    public string? Link(string? routeName, object? values)
    {
        return "/";
    }
    public string? RouteUrl(UrlRouteContext routeContext)
    {
        return "/";
    }
}