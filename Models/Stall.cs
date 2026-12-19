namespace BudDyMeal.Models;

public class Stall
{
    public int StallId { get; set; } // Unique numeric PK (1..27)
    public string Name { get; set; } = "";
    public int StallNumber { get; set; } // Physical slot number on the lagoon map (e.g., 9)

    public bool IsOpen { get; set; } = true;
}