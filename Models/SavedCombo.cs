
using System.ComponentModel.DataAnnotations;

namespace BudDyMeal.Models;

public class SavedCombo
{
    [Key]
    public int ComboId { get; set; }

    public int UserId { get; set; }

    [Required(ErrorMessage = "Combo name is required.")]
    [StringLength(100, ErrorMessage = "Combo name cannot exceed 100 characters.")]
    public string ComboName { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "100000",
        ErrorMessage = "Total cost must be greater than ₱0 and cannot exceed ₱15,000.")]
    public decimal TotalCost { get; set; }

    public string SelectedItemId { get; set; } = string.Empty;
}
