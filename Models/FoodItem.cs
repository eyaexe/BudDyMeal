
using System.ComponentModel.DataAnnotations;

namespace BudDyMeal.Models;

public class FoodItem
{
    [Key]
    public int ItemId { get; set; }

    [Required(ErrorMessage = "Please select a stall.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid stall.")]
    public int StallId { get; set; }
    
    [Display(Name = "Food Item Name")]
    [Required(ErrorMessage = "Food item name is required.")]
    [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters.")]
    public string Name { get; set; } = "";

    [RegularExpression(
        @"^(|Small|Medium|Large)$",
        ErrorMessage = "Size must be Small, Medium, or Large."
    )]
    public string? Size { get; set; }

    [Required(ErrorMessage = "Please select a category.")]
    [RegularExpression(
        @"^(Rice Meal|Dish|Drink|Snack)$",
        ErrorMessage = "Please select a valid category."
    )]
    public string Category { get; set; } = "";

    [Required(ErrorMessage = "Price is required.")]
    [Range(typeof(decimal), "0.01", "10000",
        ErrorMessage = "Price must be greater than ₱0 and cannot exceed ₱10,000.")]
    public decimal Price { get; set; }

    public bool IsAvailable { get; set; } = true;

    public DateTime LastUpdated { get; set; } = DateTime.Now;

    public string DisplayName => Size == null ? Name : $"{Name} ({Size})";

    public string PriceStatus => (DateTime.Now - LastUpdated).TotalDays switch
    {
        <= 14 => "Updated",
        <= 30 => "Maybe Outdated",
        _ => "Outdated"
    };
}
