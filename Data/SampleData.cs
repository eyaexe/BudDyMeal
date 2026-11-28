using System.Runtime.CompilerServices;
using BudDyMeal.Models;

namespace BudDyMeal.Models;

//for development, since kulang pa prices;

public static class SampleData
{
    public static List<Stall> Stalls => new()
    {
        new Stall { StallId = 1,  StallNumber = 3,  Name = "Trina's Store" },
        new Stall { StallId = 2,  StallNumber = 6,  Name = "Pepper's Food Store" },
        new Stall { StallId = 3,  StallNumber = 8,  Name = "Kape Kuripot" },
        new Stall { StallId = 4,  StallNumber = 9,  Name = "Master Siomai" },
        new Stall { StallId = 5,  StallNumber = 9,  Name = "Potato Corner" },
        new Stall { StallId = 6,  StallNumber = 10, Name = "Beef Samgyup" },
        new Stall { StallId = 7,  StallNumber = 10, Name = "Chicken Poppers" },
        new Stall { StallId = 8,  StallNumber = 11, Name = "Cuadro De J" },
        new Stall { StallId = 9,  StallNumber = 12, Name = "Fresh Fruits, Juices, and Smoothies" },
        new Stall { StallId = 10, StallNumber = 13, Name = "Fudbook Kitchenette" },
        new Stall { StallId = 11, StallNumber = 14, Name = "Rewanda's Eatery" },
        new Stall { StallId = 12, StallNumber = 15, Name = "Puroy's Eatery" },
        new Stall { StallId = 13, StallNumber = 16, Name = "Flavors of Lagoon" },
        new Stall { StallId = 14, StallNumber = 17, Name = "Shu-jin Takoyaki" },
        new Stall { StallId = 15, StallNumber = 17, Name = "Waffle Time" },
        new Stall { StallId = 16, StallNumber = 18, Name = "Liza's Eatery" },
        new Stall { StallId = 17, StallNumber = 19, Name = "J.I.B Food and Beverage" },
        new Stall { StallId = 18, StallNumber = 20, Name = "4th J Toppings" },
        new Stall { StallId = 19, StallNumber = 21, Name = "Cup of Tea" },
        new Stall { StallId = 20, StallNumber = 22, Name = "Chickenlicious Fried Chicken" },
        new Stall { StallId = 21, StallNumber = 23, Name = "Mirese Ann Caterings, Food, and Refreshments" },
        new Stall { StallId = 22, StallNumber = 24, Name = "David's Wings" },
        new Stall { StallId = 23, StallNumber = 25, Name = "Prutas Con Yelo" },
        new Stall { StallId = 24, StallNumber = 25, Name = "Mama Thess Food Corner" },
        new Stall { StallId = 25, StallNumber = 26, Name = "Donjon" },
        new Stall { StallId = 26, StallNumber = 27, Name = "Varda" },
        new Stall { StallId = 27, StallNumber = 27, Name = "Chkn Chop" },
    };

    //test prices

    public static List<FoodItem> Items => new()
    {
        new FoodItem { ItemId = 1, StallId = 1, Name = "Plain rice",    Category = "Rice",  Price = 15 },
        new FoodItem { ItemId = 2, StallId = 1, Name = "Adobo",         Category = "Ulam",  Price = 65 },
        new FoodItem { ItemId = 3, StallId = 1, Name = "Water",         Category = "Drink", Price = 25 },
        new FoodItem { ItemId = 4, StallId = 2, Name = "Lemonade",   Category = "Drink",  Price = 15 },
        new FoodItem { ItemId = 5, StallId = 2, Name = "Tocino",        Category = "Ulam",  Price = 35 },
        new FoodItem { ItemId = 6, StallId = 3, Name = "Fried chicken", Category = "Ulam",  Price = 45 },
        new FoodItem { ItemId = 7, StallId = 3, Name = "Fishball",      Category = "Snack", Price = 15 },
        new FoodItem { ItemId = 8, StallId = 4, Name = "Iced tea",      Category = "Drink", Price = 35 },
        new FoodItem { ItemId = 9, StallId = 4, Name = "Buko juice",    Category = "Drink", Price = 35 },
    };
}