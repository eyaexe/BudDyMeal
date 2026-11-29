using System.ComponentModel.DataAnnotations;

namespace BudDyMeal.Models.ViewModels
{
    public class LoginViewModel
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public string LoginType { get; set; } = "Student";
    }
}