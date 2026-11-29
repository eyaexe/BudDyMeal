using System.ComponentModel.DataAnnotations.Schema;

namespace BudDyMeal.Models;

public class Stall
{
    public int StallId { get; set; } //unique id for each store
    public string Name { get; set; } = ""; //store name
    public int StallNumber { get; set; } //store's physical stall number in the lagoon

    public bool IsOpen { get; set; } = true;

    [NotMapped]

    public bool IsMatched { get; set; }
}