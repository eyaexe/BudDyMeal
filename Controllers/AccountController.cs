using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using BudDyMeal.Data;
using BudDyMeal.Models;
using BudDyMeal.Models.ViewModels;

namespace BudDyMeal.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly PasswordHasher<User> _passwordHasher = new();

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Account/Login
        [HttpGet]
        public IActionResult Login(int? saveItemId = null)
        {
            ViewBag.SaveItemId = saveItemId;
            return View(new LoginViewModel());
        }

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, int? saveItemId = null)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.SaveItemId = saveItemId;
                return View(model);
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == model.Email);

            if (user == null ||
                _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, model.Password) == PasswordVerificationResult.Failed)
            {
                ViewBag.SaveItemId = saveItemId;
                ModelState.AddModelError("", "Invalid email or password.");
                return View(model);
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

            Console.WriteLine("LOGIN EMAIL: " + user.Email);
            Console.WriteLine("LOGIN ROLE: " + user.Role);

            // If the user clicked Save before logging in, save that meal automatically now
            if (saveItemId.HasValue && saveItemId.Value > 0)
            {
                var foodItem = await _context.FoodItems.FindAsync(saveItemId.Value);
                if (foodItem != null)
                {
                    _context.SavedCombos.Add(new SavedCombo
                    {
                        UserId = user.Id,
                        ComboName = foodItem.DisplayName,
                        SelectedItemId = foodItem.ItemId.ToString(),
                        TotalCost = foodItem.Price
                    });
                    await _context.SaveChangesAsync();
                }
            }

            if(user.Role == "Admin")
            {
                return RedirectToAction("Index", "FoodItem");
            }
            
            return RedirectToAction("Index", "Home");

        }

        // GET: /Account/Register
        [HttpGet]
        public IActionResult Register(int? saveItemId = null)
        {
            ViewBag.SaveItemId = saveItemId;
            return View();
        }

        // POST: /Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(string fullName, string email, string password, string confirmPassword, int? saveItemId = null)
        {
            if (string.IsNullOrWhiteSpace(password) ||
                password.Length < 8 ||
                !password.Any(char.IsLower) ||
                !password.Any(char.IsDigit) ||
                !password.Any(c => !char.IsLetterOrDigit(c)))
            {
                ViewBag.SaveItemId = saveItemId;
                ViewBag.Error = "Password must be at least 8 characters, containing an alphanumeric character (a-z, 0-9) and a non-alphanumeric character.";
                return View();
            }

            if (password != confirmPassword)
            {
                ViewBag.SaveItemId = saveItemId;
                ViewBag.Error = "Passwords do not match.";
                return View();
            }

            if (await _context.Users.AnyAsync(u => u.Email == email))
            {
                ViewBag.SaveItemId = saveItemId;
                ViewBag.Error = "Email is already registered.";
                return View();
            }

            var newUser = new User
            {
                FullName = fullName,
                Email = email,
                Role = "Student"
            };
            newUser.PasswordHash = _passwordHasher.HashPassword(newUser, password);

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Account created! Please log in.";
            return RedirectToAction("Login", new { saveItemId });
        }

        // POST: /Account/Logout
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        public IActionResult AccessDenied()
        {
            return Content("Access Denied: You do not have permission to view this page.");
        }
    }
}