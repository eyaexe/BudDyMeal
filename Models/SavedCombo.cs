using System.ComponentModel.DataAnnotations;

namespace BudDyMeal.Models;

public class SavedCombo
{
    [Key]
    public int ComboId { get; set; }

    public int UserId { get; set; }

    [Required]
    [StringLength(100)]
    public string ComboName { get; set; } = string.Empty; 

    [Range(0, 100000)]
    public decimal TotalCost { get; set; }

    public string SelectedItemId { get; set; } = string.Empty;
}