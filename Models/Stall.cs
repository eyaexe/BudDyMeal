using System.ComponentModel.DataAnnotations.Schema;

namespace BudDyMeal.Models;

public class Stall
{
    public int StallId { get; set; } // Unique numeric PK (1..27)
    public string Name { get; set; } = "";
    public int StallNumber { get; set; } // Physical slot number on the lagoon map (e.g., 9)
    public string DisplayCode { get; set; } = ""; // Label shown on map/cards (e.g., "9", "9A")

    public bool IsOpen { get; set; } = true;

    [NotMapped]
    public bool IsMatched { get; set; }
}