using Microsoft.AspNetCore.Identity;
using BudDyMeal.Models;

namespace BudDyMeal.Data;

public static class SampleData
{
    private static readonly DateTime MenuDate = new(2026, 12, 19);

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

    public static List<FoodItem> Items => new()
    {
        // --- STALL 3: Trina's Store (StallId = 1) ---
        new FoodItem { StallId = 1, Name = "Sizzling Sisig", Category = "Dish", Price = 75, LastUpdated = MenuDate },
        new FoodItem { StallId = 1, Name = "Regular Meal (1 Rice)", Category = "Rice Meal", Price = 75, LastUpdated = MenuDate },
        new FoodItem { StallId = 1, Name = "Regular Meal (2 Rice)", Category = "Rice Meal", Price = 85, LastUpdated = MenuDate },

        // --- STALL 6: Pepper's Food Store (StallId = 2) ---
        new FoodItem { StallId = 2, Name = "Ham Fried Rice", Category = "Rice Meal", Price = 55, LastUpdated = MenuDate },
        new FoodItem { StallId = 2, Name = "Hotdog Fried Rice", Category = "Rice Meal", Price = 55, LastUpdated = MenuDate },
        new FoodItem { StallId = 2, Name = "Chicken Cajun Fried Rice", Category = "Rice Meal", Price = 60, LastUpdated = MenuDate },
        new FoodItem { StallId = 2, Name = "Beef Fried Rice", Category = "Rice Meal", Price = 75, LastUpdated = MenuDate },
        new FoodItem { StallId = 2, Name = "Seafood Fried Rice", Category = "Rice Meal", Price = 80, LastUpdated = MenuDate },
        new FoodItem { StallId = 2, Name = "Tofu Squares w/ Rice", Category = "Rice Meal", Price = 50, LastUpdated = MenuDate },
        new FoodItem { StallId = 2, Name = "Homemade Siomai w/ Rice", Category = "Rice Meal", Price = 60, LastUpdated = MenuDate },
        new FoodItem { StallId = 2, Name = "Chicwing w/ Rice", Category = "Rice Meal", Price = 70, LastUpdated = MenuDate },
        new FoodItem { StallId = 2, Name = "Chicken Sisig w/ Rice", Category = "Rice Meal", Price = 70, LastUpdated = MenuDate },
        new FoodItem { StallId = 2, Name = "Pork Sisig w/ Rice", Category = "Rice Meal", Price = 75, LastUpdated = MenuDate },
        new FoodItem { StallId = 2, Name = "Squid Flower w/ Rice", Category = "Rice Meal", Price = 75, LastUpdated = MenuDate },
        new FoodItem { StallId = 2, Name = "Cordon Bleu w/ Rice", Category = "Rice Meal", Price = 80, LastUpdated = MenuDate },
        new FoodItem { StallId = 2, Name = "Hungarian Sausage w/ Rice", Category = "Rice Meal", Price = 80, LastUpdated = MenuDate },
        new FoodItem { StallId = 2, Name = "Breaded Porkchop w/ Rice", Category = "Rice Meal", Price = 80, LastUpdated = MenuDate },
        new FoodItem { StallId = 2, Name = "Classic Spaghetti", Category = "Snack", Price = 55, LastUpdated = MenuDate },
        new FoodItem { StallId = 2, Name = "Ham Carbonara", Category = "Snack", Price = 55, LastUpdated = MenuDate },
        new FoodItem { StallId = 2, Name = "Chicken Cajun Alfredo", Category = "Snack", Price = 60, LastUpdated = MenuDate },
        new FoodItem { StallId = 2, Name = "Ham and Egg Sandwich", Category = "Snack", Price = 75, LastUpdated = MenuDate },
        new FoodItem { StallId = 2, Name = "Chicken Pastil and Egg Sandwich", Category = "Snack", Price = 80, LastUpdated = MenuDate },
        new FoodItem { StallId = 2, Name = "Kani Sandwich", Category = "Snack", Price = 85, LastUpdated = MenuDate },

        // --- STALL 8: Kape Kuripot (StallId = 3) ---
        new FoodItem { StallId = 3, Name = "Kape Matcha", Category = "Drink", Price = 48, LastUpdated = MenuDate },
        new FoodItem { StallId = 3, Name = "Kape Latte", Category = "Drink", Price = 48, LastUpdated = MenuDate },
        new FoodItem { StallId = 3, Name = "Kape Chocolate", Category = "Drink", Price = 38, LastUpdated = MenuDate },
        new FoodItem { StallId = 3, Name = "Kape Caramel", Category = "Drink", Price = 48, LastUpdated = MenuDate },
        new FoodItem { StallId = 3, Name = "Kape Hazelnut", Category = "Drink", Price = 48, LastUpdated = MenuDate },
        new FoodItem { StallId = 3, Name = "Kape Seasalt", Category = "Drink", Price = 48, LastUpdated = MenuDate },

        // --- STALL 9: Master Siomai (StallId = 4) & Potato Corner (StallId = 5) ---
        new FoodItem { StallId = 4, Name = "Sharkfin Siomai (4pcs)", Category = "Snack", Price = 55, LastUpdated = MenuDate },
        new FoodItem { StallId = 4, Name = "Pork and Shrimp Siomai (4pcs)", Category = "Snack", Price = 65, LastUpdated = MenuDate },
        new FoodItem { StallId = 4, Name = "Japanese Siomai (4pcs)", Category = "Snack", Price = 65, LastUpdated = MenuDate },
        new FoodItem { StallId = 4, Name = "Beef Siomai (4pcs)", Category = "Snack", Price = 60, LastUpdated = MenuDate },
        new FoodItem { StallId = 4, Name = "Plain Rice", Category = "Rice Meal", Price = 10, LastUpdated = MenuDate },
        new FoodItem { StallId = 5, Name = "Flavored Fries (Cheese/BBQ/Sour Cream/Chili BBQ/Sweet Corn)", Size = "Regular", Category = "Snack", Price = 42, LastUpdated = MenuDate },
        new FoodItem { StallId = 5, Name = "Flavored Fries", Size = "Large", Category = "Snack", Price = 69, LastUpdated = MenuDate },
        new FoodItem { StallId = 5, Name = "Flavored Fries", Size = "Jumbo", Category = "Snack", Price = 99, LastUpdated = MenuDate },
        new FoodItem { StallId = 5, Name = "Flavored Fries", Size = "Mega", Category = "Snack", Price = 129, LastUpdated = MenuDate },
        new FoodItem { StallId = 5, Name = "Flavored Fries", Size = "Giga", Category = "Snack", Price = 200, LastUpdated = MenuDate },
        new FoodItem { StallId = 5, Name = "Flavored Fries", Size = "Tera", Category = "Snack", Price = 230, LastUpdated = MenuDate },
        new FoodItem { StallId = 5, Name = "Loopys Fries", Size = "Large", Category = "Snack", Price = 75, LastUpdated = MenuDate },
        new FoodItem { StallId = 5, Name = "Loopys Fries", Size = "Mega", Category = "Snack", Price = 135, LastUpdated = MenuDate },
        new FoodItem { StallId = 5, Name = "Crunchy Chicken Pops", Size = "Regular", Category = "Snack", Price = 79, LastUpdated = MenuDate },
        new FoodItem { StallId = 5, Name = "Crunchy Chicken Pops", Size = "Large", Category = "Snack", Price = 99, LastUpdated = MenuDate },
        new FoodItem { StallId = 5, Name = "Crunchy Chicken Pops", Size = "Mega", Category = "Snack", Price = 199, LastUpdated = MenuDate },
        new FoodItem { StallId = 5, Name = "Bottled Water", Category = "Drink", Price = 25, LastUpdated = MenuDate },
        new FoodItem { StallId = 5, Name = "Softdrinks", Category = "Drink", Price = 45, LastUpdated = MenuDate },

        // --- STALL 10: Beef Samgyup (StallId = 6) & Chicken Poppers (StallId = 7) ---
        new FoodItem { StallId = 6, Name = "Naked Kare-Kare Crispy Bagnet w/ Rice", Size = "Solo", Category = "Rice Meal", Price = 99, LastUpdated = MenuDate },
        new FoodItem { StallId = 6, Name = "Naked Kare-Kare Crispy Bagnet w/ Rice", Size = "Big", Category = "Rice Meal", Price = 120, LastUpdated = MenuDate },
        new FoodItem { StallId = 6, Name = "Chicken Pastil w/ Rice (B1T1)", Category = "Rice Meal", Price = 65, LastUpdated = MenuDate },
        new FoodItem { StallId = 6, Name = "Beef Samgyup w/ Rice (B1T1)", Category = "Rice Meal", Price = 110, LastUpdated = MenuDate },
        new FoodItem { StallId = 6, Name = "Crispy Bagnet w/ Rice", Category = "Rice Meal", Price = 75, LastUpdated = MenuDate },
        new FoodItem { StallId = 6, Name = "BBQ on Stick (2pcs) w/ Rice", Category = "Rice Meal", Price = 75, LastUpdated = MenuDate },
        new FoodItem { StallId = 6, Name = "Grilled Hotdog w/ Rice", Category = "Rice Meal", Price = 50, LastUpdated = MenuDate },
        new FoodItem { StallId = 6, Name = "Chicken Pastil Solo", Category = "Rice Meal", Price = 45, LastUpdated = MenuDate },
        new FoodItem { StallId = 6, Name = "Bagnet Kare-Kare Solo w/ Rice", Category = "Rice Meal", Price = 99, LastUpdated = MenuDate },
        new FoodItem { StallId = 6, Name = "Beef Samgyup w/ Rice", Category = "Rice Meal", Price = 75, LastUpdated = MenuDate },
        new FoodItem { StallId = 6, Name = "Bicol Express w/ Rice", Category = "Rice Meal", Price = 99, LastUpdated = MenuDate },
        new FoodItem { StallId = 7, Name = "Tiger Brown Sugar Boba Milk Tea", Size = "Medium", Category = "Drink", Price = 49, LastUpdated = MenuDate },
        new FoodItem { StallId = 7, Name = "Tiger Brown Sugar Boba Milk Tea", Size = "Large", Category = "Drink", Price = 59, LastUpdated = MenuDate },
        new FoodItem { StallId = 7, Name = "Mac and Cheese w/ Chicken Poppers", Category = "Snack", Price = 70, LastUpdated = MenuDate },
        new FoodItem { StallId = 7, Name = "Mac and Cheese w/ Chicken Poppers (B1T1)", Category = "Snack", Price = 130, LastUpdated = MenuDate },
        new FoodItem { StallId = 7, Name = "Wendy's Fries w/ Mac & Cheese and Chicken Poppers", Category = "Snack", Price = 99, LastUpdated = MenuDate },
        new FoodItem { StallId = 7, Name = "Lumpiang Shanghai w/ Rice (B1T1)", Category = "Rice Meal", Price = 70, LastUpdated = MenuDate },
        new FoodItem { StallId = 7, Name = "Korean Spam w/ Rice (B1T1)", Category = "Rice Meal", Price = 70, LastUpdated = MenuDate },
        new FoodItem { StallId = 7, Name = "New Yorker Cheesedog (B1T1)", Category = "Snack", Price = 70, LastUpdated = MenuDate },
        new FoodItem { StallId = 7, Name = "Chicken Poppers w/ Rice", Category = "Rice Meal", Price = 55, LastUpdated = MenuDate },
        new FoodItem { StallId = 7, Name = "Chicken Poppers w/ Rice (B1T1)", Category = "Rice Meal", Price = 99, LastUpdated = MenuDate },
        new FoodItem { StallId = 7, Name = "Beef Enoki on a Stick", Category = "Snack", Price = 65, LastUpdated = MenuDate },
        new FoodItem { StallId = 7, Name = "Beef Enoki w/ Rice", Category = "Rice Meal", Price = 75, LastUpdated = MenuDate },
        new FoodItem { StallId = 7, Name = "Sisig w/ Rice", Category = "Rice Meal", Price = 70, LastUpdated = MenuDate },

        // --- STALL 11: Cuadro De J (StallId = 8) ---
        new FoodItem { StallId = 8, Name = "Shanghai Fried Rice (Solo)", Category = "Rice Meal", Price = 45, LastUpdated = MenuDate },
        new FoodItem { StallId = 8, Name = "Shanghai Fried Rice (B1T1)", Category = "Rice Meal", Price = 80, LastUpdated = MenuDate },
        new FoodItem { StallId = 8, Name = "Meatballs Fried Rice (Solo)", Category = "Rice Meal", Price = 45, LastUpdated = MenuDate },
        new FoodItem { StallId = 8, Name = "Meatballs Fried Rice (B1T1)", Category = "Rice Meal", Price = 80, LastUpdated = MenuDate },
        new FoodItem { StallId = 8, Name = "Longganisa Fried Rice (Solo)", Category = "Rice Meal", Price = 45, LastUpdated = MenuDate },
        new FoodItem { StallId = 8, Name = "Longganisa Fried Rice (B1T1)", Category = "Rice Meal", Price = 80, LastUpdated = MenuDate },
        new FoodItem { StallId = 8, Name = "Embotido Fried Rice (Solo)", Category = "Rice Meal", Price = 45, LastUpdated = MenuDate },
        new FoodItem { StallId = 8, Name = "Embotido Fried Rice (B1T1)", Category = "Rice Meal", Price = 80, LastUpdated = MenuDate },
        new FoodItem { StallId = 8, Name = "Hotdog Fried Rice (Solo)", Category = "Rice Meal", Price = 45, LastUpdated = MenuDate },
        new FoodItem { StallId = 8, Name = "Hotdog Fried Rice (B1T1)", Category = "Rice Meal", Price = 80, LastUpdated = MenuDate },
        new FoodItem { StallId = 8, Name = "Tofu Sisig Fried Rice (Solo)", Category = "Rice Meal", Price = 50, LastUpdated = MenuDate },
        new FoodItem { StallId = 8, Name = "Tofu Sisig Fried Rice (B1T1)", Category = "Rice Meal", Price = 90, LastUpdated = MenuDate },
        new FoodItem { StallId = 8, Name = "Korean Spam Fried Rice (Solo)", Category = "Rice Meal", Price = 50, LastUpdated = MenuDate },
        new FoodItem { StallId = 8, Name = "Korean Spam Fried Rice (B1T1)", Category = "Rice Meal", Price = 90, LastUpdated = MenuDate },
        new FoodItem { StallId = 8, Name = "Burger Steak Fried Rice (Solo)", Category = "Rice Meal", Price = 50, LastUpdated = MenuDate },
        new FoodItem { StallId = 8, Name = "Burger Steak Fried Rice (B1T1)", Category = "Rice Meal", Price = 90, LastUpdated = MenuDate },
        new FoodItem { StallId = 8, Name = "Siomai Fried Rice (Solo)", Category = "Rice Meal", Price = 50, LastUpdated = MenuDate },
        new FoodItem { StallId = 8, Name = "Siomai Fried Rice (B1T1)", Category = "Rice Meal", Price = 90, LastUpdated = MenuDate },
        new FoodItem { StallId = 8, Name = "Hungarian Fried Rice (Solo)", Category = "Rice Meal", Price = 70, LastUpdated = MenuDate },
        new FoodItem { StallId = 8, Name = "Hungarian Fried Rice (B1T1)", Category = "Rice Meal", Price = 120, LastUpdated = MenuDate },
        new FoodItem { StallId = 8, Name = "Chicken Fillet Fried Rice (Solo)", Category = "Rice Meal", Price = 70, LastUpdated = MenuDate },
        new FoodItem { StallId = 8, Name = "Chicken Fillet Fried Rice (B1T1)", Category = "Rice Meal", Price = 120, LastUpdated = MenuDate },
        new FoodItem { StallId = 8, Name = "Fish Fillet Fried Rice (Solo)", Category = "Rice Meal", Price = 70, LastUpdated = MenuDate },
        new FoodItem { StallId = 8, Name = "Fish Fillet Fried Rice (B1T1)", Category = "Rice Meal", Price = 120, LastUpdated = MenuDate },
        new FoodItem { StallId = 8, Name = "Tonkatsu Fried Rice (Solo)", Category = "Rice Meal", Price = 70, LastUpdated = MenuDate },
        new FoodItem { StallId = 8, Name = "Tonkatsu Fried Rice (B1T1)", Category = "Rice Meal", Price = 120, LastUpdated = MenuDate },
        new FoodItem { StallId = 8, Name = "Shawarma Rice (Solo)", Category = "Rice Meal", Price = 65, LastUpdated = MenuDate },
        new FoodItem { StallId = 8, Name = "Shawarma Rice (B1T1)", Category = "Rice Meal", Price = 109, LastUpdated = MenuDate },
        new FoodItem { StallId = 8, Name = "Beef Pepper Rice (Solo)", Category = "Rice Meal", Price = 75, LastUpdated = MenuDate },
        new FoodItem { StallId = 8, Name = "Beef Pepper Rice (B1T1)", Category = "Rice Meal", Price = 129, LastUpdated = MenuDate },
        new FoodItem { StallId = 8, Name = "Pad Kra Pao (Solo)", Category = "Rice Meal", Price = 75, LastUpdated = MenuDate },
        new FoodItem { StallId = 8, Name = "Pad Kra Pao (B1T1)", Category = "Rice Meal", Price = 129, LastUpdated = MenuDate },

        // --- STALL 12: Fresh Fruits, Juices, and Smoothies (StallId = 9) ---
        new FoodItem { StallId = 9, Name = "Lemonade", Category = "Drink", Price = 25, LastUpdated = MenuDate },

        // --- STALL 13: Fudbook Kitchenette (StallId = 10) ---
        new FoodItem { StallId = 10, Name = "Egg Sandwich", Category = "Snack", Price = 25, LastUpdated = MenuDate },
        new FoodItem { StallId = 10, Name = "Egg Sandwich w/ Cheese", Category = "Snack", Price = 30, LastUpdated = MenuDate },
        new FoodItem { StallId = 10, Name = "Ham Sandwich", Category = "Snack", Price = 25, LastUpdated = MenuDate },
        new FoodItem { StallId = 10, Name = "Ham Sandwich w/ Cheese", Category = "Snack", Price = 30, LastUpdated = MenuDate },
        new FoodItem { StallId = 10, Name = "Chicken Onion Ring w/ Rice", Category = "Rice Meal", Price = 50, LastUpdated = MenuDate },
        new FoodItem { StallId = 10, Name = "Sharkfin Siomai Rice", Category = "Rice Meal", Price = 50, LastUpdated = MenuDate },
        new FoodItem { StallId = 10, Name = "Student Meal: Fried Chicken w/ Rice", Category = "Rice Meal", Price = 50, LastUpdated = MenuDate },
        new FoodItem { StallId = 10, Name = "Student Meal: Chicken Fillet w/ Rice", Category = "Rice Meal", Price = 50, LastUpdated = MenuDate },
        new FoodItem { StallId = 10, Name = "Student Meal: Pork Sisig w/ Rice", Category = "Rice Meal", Price = 50, LastUpdated = MenuDate },
        new FoodItem { StallId = 10, Name = "Fried Chicken w/ Rice & Drinks (L)", Category = "Rice Meal", Price = 75, LastUpdated = MenuDate },
        new FoodItem { StallId = 10, Name = "Chicken Fillet w/ Rice & Drinks (L)", Category = "Rice Meal", Price = 75, LastUpdated = MenuDate },
        new FoodItem { StallId = 10, Name = "Sisig w/ Rice & Drinks (L)", Category = "Rice Meal", Price = 75, LastUpdated = MenuDate },
        new FoodItem { StallId = 10, Name = "Beef Submarine w/ Rice & Drinks (L)", Category = "Rice Meal", Price = 85, LastUpdated = MenuDate },
        new FoodItem { StallId = 10, Name = "Tocino w/ Rice & Drinks (L)", Category = "Rice Meal", Price = 85, LastUpdated = MenuDate },
        new FoodItem { StallId = 10, Name = "Fried/Steamed Siomai w/ Rice & Drinks (L)", Category = "Rice Meal", Price = 65, LastUpdated = MenuDate },
        new FoodItem { StallId = 10, Name = "Burger Steak w/ Rice & Drinks (L)", Category = "Rice Meal", Price = 75, LastUpdated = MenuDate },
        new FoodItem { StallId = 10, Name = "Sisig Rice", Category = "Rice Meal", Price = 70, LastUpdated = MenuDate },
        new FoodItem { StallId = 10, Name = "Burger (B1T1)", Category = "Snack", Price = 30, LastUpdated = MenuDate },
        new FoodItem { StallId = 10, Name = "Siomai (4pcs)", Category = "Snack", Price = 35, LastUpdated = MenuDate },
        new FoodItem { StallId = 10, Name = "Iced Coffee", Size = "Medium", Category = "Drink", Price = 30, LastUpdated = MenuDate },
        new FoodItem { StallId = 10, Name = "Iced Coffee", Size = "Large", Category = "Drink", Price = 45, LastUpdated = MenuDate },
        new FoodItem { StallId = 10, Name = "Iced Coffee", Size = "XL", Category = "Drink", Price = 65, LastUpdated = MenuDate },
        new FoodItem { StallId = 10, Name = "Melon Juice", Size = "Medium", Category = "Drink", Price = 20, LastUpdated = MenuDate },
        new FoodItem { StallId = 10, Name = "Melon Juice", Size = "Large", Category = "Drink", Price = 25, LastUpdated = MenuDate },
        new FoodItem { StallId = 10, Name = "Melon Juice", Size = "XL", Category = "Drink", Price = 45, LastUpdated = MenuDate },
        new FoodItem { StallId = 10, Name = "Lemon Iced Tea", Size = "Medium", Category = "Drink", Price = 20, LastUpdated = MenuDate },
        new FoodItem { StallId = 10, Name = "Lemon Iced Tea", Size = "Large", Category = "Drink", Price = 25, LastUpdated = MenuDate },
        new FoodItem { StallId = 10, Name = "Lemon Iced Tea", Size = "XL", Category = "Drink", Price = 45, LastUpdated = MenuDate },
        new FoodItem { StallId = 10, Name = "Red Tea", Size = "Medium", Category = "Drink", Price = 20, LastUpdated = MenuDate },
        new FoodItem { StallId = 10, Name = "Red Tea", Size = "Large", Category = "Drink", Price = 25, LastUpdated = MenuDate },
        new FoodItem { StallId = 10, Name = "Red Tea", Size = "XL", Category = "Drink", Price = 45, LastUpdated = MenuDate },

        // --- STALL 14: Rewanda's Eatery (StallId = 11) ---
        new FoodItem { StallId = 11, Name = "Red Iced Tea", Size = "Small", Category = "Drink", Price = 25, LastUpdated = MenuDate },
        new FoodItem { StallId = 11, Name = "Red Iced Tea", Size = "Medium", Category = "Drink", Price = 35, LastUpdated = MenuDate },
        new FoodItem { StallId = 11, Name = "Red Iced Tea", Size = "Large", Category = "Drink", Price = 45, LastUpdated = MenuDate },
        new FoodItem { StallId = 11, Name = "Red Iced Tea", Size = "XL", Category = "Drink", Price = 60, LastUpdated = MenuDate },
        new FoodItem { StallId = 11, Name = "Matcha Drink", Category = "Drink", Price = 35, LastUpdated = MenuDate },
        new FoodItem { StallId = 11, Name = "Milo Cream-O", Category = "Drink", Price = 35, LastUpdated = MenuDate },
        new FoodItem { StallId = 11, Name = "Iced Coffee", Category = "Drink", Price = 35, LastUpdated = MenuDate },
        new FoodItem { StallId = 11, Name = "Mango Graham", Category = "Drink", Price = 45, LastUpdated = MenuDate },
        new FoodItem { StallId = 11, Name = "Ube Tapioca", Category = "Drink", Price = 45, LastUpdated = MenuDate },

        // --- STALL 15: Puroy's Eatery (StallId = 12) ---
        new FoodItem { StallId = 12, Name = "Fruit Shake (Apple/Mango/Melon/Kiwi/Lychee/Avocado/Strawberry/Watermelon)", Size = "Medium", Category = "Drink", Price = 75, LastUpdated = MenuDate },
        new FoodItem { StallId = 12, Name = "Fruit Shake (All Flavors)", Size = "Large", Category = "Drink", Price = 85, LastUpdated = MenuDate },
        new FoodItem { StallId = 12, Name = "Avocado/Mango Graham Shake", Size = "Medium", Category = "Drink", Price = 80, LastUpdated = MenuDate },
        new FoodItem { StallId = 12, Name = "Avocado/Mango Graham Shake", Size = "Large", Category = "Drink", Price = 90, LastUpdated = MenuDate },
        new FoodItem { StallId = 12, Name = "Lemonade", Size = "Medium", Category = "Drink", Price = 25, LastUpdated = MenuDate },
        new FoodItem { StallId = 12, Name = "Lemonade", Size = "Large", Category = "Drink", Price = 35, LastUpdated = MenuDate },
        new FoodItem { StallId = 12, Name = "Iced Coffee", Category = "Drink", Price = 35, LastUpdated = MenuDate },
        new FoodItem { StallId = 12, Name = "Fruit Juice", Category = "Drink", Price = 45, LastUpdated = MenuDate },
        new FoodItem { StallId = 12, Name = "Nata Con Yelo", Category = "Snack", Price = 40, LastUpdated = MenuDate },
        new FoodItem { StallId = 12, Name = "Mais Con Yelo", Category = "Snack", Price = 40, LastUpdated = MenuDate },
        new FoodItem { StallId = 12, Name = "Mango Tapioca", Category = "Drink", Price = 50, LastUpdated = MenuDate },
        new FoodItem { StallId = 12, Name = "Iced Fudge Chocolate / Caramel", Category = "Drink", Price = 60, LastUpdated = MenuDate },
        new FoodItem { StallId = 12, Name = "Iced Fudge Coffee / Milo / Ube", Category = "Drink", Price = 65, LastUpdated = MenuDate },
        new FoodItem { StallId = 12, Name = "Creamy Seltzer", Size = "Medium", Category = "Drink", Price = 50, LastUpdated = MenuDate },
        new FoodItem { StallId = 12, Name = "Creamy Seltzer", Size = "Large", Category = "Drink", Price = 60, LastUpdated = MenuDate },
        new FoodItem { StallId = 12, Name = "Creamy Seltzer (Yakult)", Size = "Medium", Category = "Drink", Price = 55, LastUpdated = MenuDate },
        new FoodItem { StallId = 12, Name = "Creamy Seltzer (Yakult)", Size = "Large", Category = "Drink", Price = 65, LastUpdated = MenuDate },
        new FoodItem { StallId = 12, Name = "Seltzer", Size = "Medium", Category = "Drink", Price = 40, LastUpdated = MenuDate },
        new FoodItem { StallId = 12, Name = "Seltzer", Size = "Large", Category = "Drink", Price = 50, LastUpdated = MenuDate },

        // --- STALL 16: Flavors of Lagoon (StallId = 13) ---
        new FoodItem { StallId = 13, Name = "Bacon Hotdog Rice", Category = "Rice Meal", Price = 60, LastUpdated = MenuDate },
        new FoodItem { StallId = 13, Name = "Combo Hotdog Rice", Category = "Rice Meal", Price = 45, LastUpdated = MenuDate },
        new FoodItem { StallId = 13, Name = "Hotdog on a Stick", Category = "Snack", Price = 35, LastUpdated = MenuDate },
        new FoodItem { StallId = 13, Name = "Cheesy Regular Burger", Category = "Snack", Price = 25, LastUpdated = MenuDate },
        new FoodItem { StallId = 13, Name = "Cheesy Regular Burger (B1T1)", Category = "Snack", Price = 40, LastUpdated = MenuDate },
        new FoodItem { StallId = 13, Name = "Cheesy Biggy Burger", Category = "Snack", Price = 40, LastUpdated = MenuDate },
        new FoodItem { StallId = 13, Name = "Cheesy Regular Bacon Burger", Category = "Snack", Price = 35, LastUpdated = MenuDate },
        new FoodItem { StallId = 13, Name = "Cheesy Biggy Bacon Burger", Category = "Snack", Price = 60, LastUpdated = MenuDate },
        new FoodItem { StallId = 13, Name = "Cheesy Jumbo Hotdog Sandwich", Category = "Snack", Price = 35, LastUpdated = MenuDate },
        new FoodItem { StallId = 13, Name = "Cheesy Fewa", Category = "Snack", Price = 65, LastUpdated = MenuDate },
        new FoodItem { StallId = 13, Name = "Footlong Sandwich", Category = "Snack", Price = 45, LastUpdated = MenuDate },
        new FoodItem { StallId = 13, Name = "Siomai Rice", Category = "Rice Meal", Price = 40, LastUpdated = MenuDate },
        new FoodItem { StallId = 13, Name = "Shanghai w/ Rice", Category = "Rice Meal", Price = 50, LastUpdated = MenuDate },
        new FoodItem { StallId = 13, Name = "Tonkatsu w/ Rice", Category = "Rice Meal", Price = 70, LastUpdated = MenuDate },
        new FoodItem { StallId = 13, Name = "Hungarian w/ Rice", Category = "Rice Meal", Price = 75, LastUpdated = MenuDate },
        new FoodItem { StallId = 13, Name = "Spamsilog", Category = "Rice Meal", Price = 60, LastUpdated = MenuDate },
        new FoodItem { StallId = 13, Name = "Hotsilog", Category = "Rice Meal", Price = 60, LastUpdated = MenuDate },
        new FoodItem { StallId = 13, Name = "Chicken Fillet w/ Rice", Category = "Rice Meal", Price = 80, LastUpdated = MenuDate },
        new FoodItem { StallId = 13, Name = "Tofu w/ Rice", Category = "Rice Meal", Price = 60, LastUpdated = MenuDate },
        new FoodItem { StallId = 13, Name = "Burger Steak w/ Rice", Category = "Rice Meal", Price = 55, LastUpdated = MenuDate },
        new FoodItem { StallId = 13, Name = "Fish Fillet w/ Rice", Category = "Rice Meal", Price = 65, LastUpdated = MenuDate },
        new FoodItem { StallId = 13, Name = "BBQ Wing w/ Rice", Category = "Rice Meal", Price = 65, LastUpdated = MenuDate },
        new FoodItem { StallId = 13, Name = "Garlic Parmesan / Teriyaki / Honey Butter / Buffalo Wings w/ Rice", Category = "Rice Meal", Price = 75, LastUpdated = MenuDate },
        new FoodItem { StallId = 13, Name = "Katsu Curry w/ Rice", Category = "Rice Meal", Price = 80, LastUpdated = MenuDate },
        new FoodItem { StallId = 13, Name = "Hash Brown", Category = "Snack", Price = 25, LastUpdated = MenuDate },
        new FoodItem { StallId = 13, Name = "French Fries", Category = "Snack", Price = 40, LastUpdated = MenuDate },
        new FoodItem { StallId = 13, Name = "Tteokbokki Fish Cake", Category = "Snack", Price = 25, LastUpdated = MenuDate },
        new FoodItem { StallId = 13, Name = "Fried Noodles w/ Siomai", Category = "Snack", Price = 50, LastUpdated = MenuDate },

        // --- STALL 17: Shu-jin Takoyaki (StallId = 14) & Waffle Time (StallId = 15) ---
        new FoodItem { StallId = 14, Name = "Takoyaki Octopus Cut (4pcs)", Category = "Snack", Price = 50, LastUpdated = MenuDate },
        new FoodItem { StallId = 14, Name = "Takoyaki Octopus Cut (8pcs + 1)", Category = "Snack", Price = 100, LastUpdated = MenuDate },
        new FoodItem { StallId = 14, Name = "Takoyaki Bacon & Cheese (4pcs)", Category = "Snack", Price = 50, LastUpdated = MenuDate },
        new FoodItem { StallId = 14, Name = "Takoyaki Bacon & Cheese (8pcs + 1)", Category = "Snack", Price = 100, LastUpdated = MenuDate },
        new FoodItem { StallId = 14, Name = "Takoyaki Crab & Corn (4pcs)", Category = "Snack", Price = 50, LastUpdated = MenuDate },
        new FoodItem { StallId = 14, Name = "Takoyaki Crab & Corn (8pcs + 1)", Category = "Snack", Price = 100, LastUpdated = MenuDate },
        new FoodItem { StallId = 15, Name = "Waffle: Cheesedog / Creamcheese / German Cheese Frank", Category = "Snack", Price = 35, LastUpdated = MenuDate },
        new FoodItem { StallId = 15, Name = "Waffle: Ham & Cheese / American Hotdog / Cheese Delite / Tuna Salad", Category = "Snack", Price = 32, LastUpdated = MenuDate },
        new FoodItem { StallId = 15, Name = "Waffle: Bavarian Cream", Category = "Snack", Price = 28, LastUpdated = MenuDate },
        new FoodItem { StallId = 15, Name = "Waffle: Belgian Chocolate", Category = "Snack", Price = 30, LastUpdated = MenuDate },
        new FoodItem { StallId = 15, Name = "Waffle: Ultimate Ube", Category = "Snack", Price = 26, LastUpdated = MenuDate },

        // --- STALL 18: Liza's Eatery (StallId = 16) ---
        new FoodItem { StallId = 16, Name = "Hotdog Sandwich", Category = "Snack", Price = 40, LastUpdated = MenuDate },
        new FoodItem { StallId = 16, Name = "Hotdog Sandwich w/ Cheese", Category = "Snack", Price = 50, LastUpdated = MenuDate },
        new FoodItem { StallId = 16, Name = "Burger (B1T1)", Category = "Snack", Price = 45, LastUpdated = MenuDate },
        new FoodItem { StallId = 16, Name = "Burger (B1T1) w/ Cheese", Category = "Snack", Price = 50, LastUpdated = MenuDate },
        new FoodItem { StallId = 16, Name = "Fewa", Category = "Snack", Price = 65, LastUpdated = MenuDate },
        new FoodItem { StallId = 16, Name = "Siomai Rice", Category = "Rice Meal", Price = 45, LastUpdated = MenuDate },
        new FoodItem { StallId = 16, Name = "Fried Noodles w/ Siomai", Category = "Snack", Price = 50, LastUpdated = MenuDate },
        new FoodItem { StallId = 16, Name = "Burger Steak w/ Rice", Category = "Rice Meal", Price = 35, LastUpdated = MenuDate },
        new FoodItem { StallId = 16, Name = "2pcs Burger Steak w/ Rice", Category = "Rice Meal", Price = 50, LastUpdated = MenuDate },
        new FoodItem { StallId = 16, Name = "Student Meal", Category = "Rice Meal", Price = 60, LastUpdated = MenuDate },
        new FoodItem { StallId = 16, Name = "Lugaw Plain", Category = "Snack", Price = 30, LastUpdated = MenuDate },
        new FoodItem { StallId = 16, Name = "Lugaw w/ Egg", Category = "Snack", Price = 50, LastUpdated = MenuDate },
        new FoodItem { StallId = 16, Name = "Lugaw w/ Isaw at Tuwalya", Category = "Snack", Price = 70, LastUpdated = MenuDate },
        new FoodItem { StallId = 16, Name = "Dumplings / Pork Siomai / Shanghai w/ Rice", Category = "Rice Meal", Price = 69, LastUpdated = MenuDate },
        new FoodItem { StallId = 16, Name = "Chicken Fillet w/ Rice", Category = "Rice Meal", Price = 79, LastUpdated = MenuDate },
        new FoodItem { StallId = 16, Name = "Shawarma", Category = "Snack", Price = 45, LastUpdated = MenuDate },
        new FoodItem { StallId = 16, Name = "Shawarma Rice", Category = "Rice Meal", Price = 79, LastUpdated = MenuDate },
        new FoodItem { StallId = 16, Name = "Shawarma Pita Meal", Category = "Snack", Price = 113, LastUpdated = MenuDate },
        new FoodItem { StallId = 16, Name = "Shawarma Rice Meal", Category = "Rice Meal", Price = 143, LastUpdated = MenuDate },
        new FoodItem { StallId = 16, Name = "Egg Mayo / Ham & Cheese / Ham & Egg / Tuna / Chicken Sandwich", Category = "Snack", Price = 39, LastUpdated = MenuDate },
        new FoodItem { StallId = 16, Name = "Fries", Category = "Snack", Price = 55, LastUpdated = MenuDate },
        new FoodItem { StallId = 16, Name = "Lemonade", Size = "Medium", Category = "Drink", Price = 25, LastUpdated = MenuDate },
        new FoodItem { StallId = 16, Name = "Lemonade", Size = "Large", Category = "Drink", Price = 35, LastUpdated = MenuDate },

        // --- STALL 19: J.I.B Food and Beverage (StallId = 17) ---
        new FoodItem { StallId = 17, Name = "Chickaboom Fries", Category = "Snack", Price = 75, LastUpdated = MenuDate },
        new FoodItem { StallId = 17, Name = "Rice Chicken Pops", Category = "Rice Meal", Price = 50, LastUpdated = MenuDate },
        new FoodItem { StallId = 17, Name = "Chicken Onion Rings Rice Bowl", Category = "Rice Meal", Price = 50, LastUpdated = MenuDate },
        new FoodItem { StallId = 17, Name = "Beef Tapa Rice Bowl", Category = "Rice Meal", Price = 50, LastUpdated = MenuDate },
        new FoodItem { StallId = 17, Name = "Mix & Match (Rice/Fries + Chicken Pop/Onion Ring/Siomai)", Category = "Rice Meal", Price = 75, LastUpdated = MenuDate },
        new FoodItem { StallId = 17, Name = "Jumbo Pork Siomai w/ Rice", Category = "Rice Meal", Price = 50, LastUpdated = MenuDate },
        new FoodItem { StallId = 17, Name = "Tortang Giniling w/ Rice", Category = "Rice Meal", Price = 40, LastUpdated = MenuDate },
        new FoodItem { StallId = 17, Name = "Tortang Talong w/ Rice", Category = "Rice Meal", Price = 40, LastUpdated = MenuDate },
        new FoodItem { StallId = 17, Name = "Sisig w/ Rice", Category = "Rice Meal", Price = 60, LastUpdated = MenuDate },
        new FoodItem { StallId = 17, Name = "Chicken Skin w/ Rice", Category = "Rice Meal", Price = 50, LastUpdated = MenuDate },
        new FoodItem { StallId = 17, Name = "Adobo w/ Rice", Category = "Rice Meal", Price = 50, LastUpdated = MenuDate },
        new FoodItem { StallId = 17, Name = "Lechon Paksiw w/ Rice", Category = "Rice Meal", Price = 60, LastUpdated = MenuDate },
        new FoodItem { StallId = 17, Name = "Fried Chicken w/ Rice", Category = "Rice Meal", Price = 60, LastUpdated = MenuDate },
        new FoodItem { StallId = 17, Name = "Lechon Kawali w/ Rice", Category = "Rice Meal", Price = 60, LastUpdated = MenuDate },
        new FoodItem { StallId = 17, Name = "Homemade Cheese Sticks", Category = "Snack", Price = 35, LastUpdated = MenuDate },
        new FoodItem { StallId = 17, Name = "Cucumber Lemonade / Lemon Iced Tea", Size = "Small", Category = "Drink", Price = 20, LastUpdated = MenuDate },
        new FoodItem { StallId = 17, Name = "Cucumber Lemonade / Lemon Iced Tea", Size = "Medium", Category = "Drink", Price = 30, LastUpdated = MenuDate },
        new FoodItem { StallId = 17, Name = "Cucumber Lemonade / Lemon Iced Tea", Size = "Large", Category = "Drink", Price = 40, LastUpdated = MenuDate },
        new FoodItem { StallId = 17, Name = "Kalamansi Juice / Milo Choco", Size = "Medium", Category = "Drink", Price = 25, LastUpdated = MenuDate },
        new FoodItem { StallId = 17, Name = "Kalamansi Juice / Milo Choco", Size = "Large", Category = "Drink", Price = 30, LastUpdated = MenuDate },
        new FoodItem { StallId = 17, Name = "Bottled Water", Size = "Medium", Category = "Drink", Price = 20, LastUpdated = MenuDate },
        new FoodItem { StallId = 17, Name = "Bottled Water", Size = "Large", Category = "Drink", Price = 30, LastUpdated = MenuDate },
        new FoodItem { StallId = 17, Name = "Softdrinks", Category = "Drink", Price = 25, LastUpdated = MenuDate },

        // --- STALL 20: 4th J Toppings (StallId = 18) ---
        new FoodItem { StallId = 18, Name = "Milky Buko Shake", Category = "Drink", Price = 69, LastUpdated = MenuDate },
        new FoodItem { StallId = 18, Name = "Fresh Buko", Size = "Medium", Category = "Drink", Price = 30, LastUpdated = MenuDate },
        new FoodItem { StallId = 18, Name = "Fresh Buko", Size = "Large", Category = "Drink", Price = 40, LastUpdated = MenuDate },
        new FoodItem { StallId = 18, Name = "Fresh Buko", Size = "500ml", Category = "Drink", Price = 55, LastUpdated = MenuDate },
        new FoodItem { StallId = 18, Name = "Lemonade", Size = "Medium", Category = "Drink", Price = 25, LastUpdated = MenuDate },
        new FoodItem { StallId = 18, Name = "Lemonade", Size = "Large", Category = "Drink", Price = 35, LastUpdated = MenuDate },
        new FoodItem { StallId = 18, Name = "Burger (B1T1)", Category = "Snack", Price = 45, LastUpdated = MenuDate },
        new FoodItem { StallId = 18, Name = "Burger (B1T1) w/ Cheese", Category = "Snack", Price = 49, LastUpdated = MenuDate },
        new FoodItem { StallId = 18, Name = "Hotdog Sandwich (B1T1)", Category = "Snack", Price = 49, LastUpdated = MenuDate },
        new FoodItem { StallId = 18, Name = "Egg / Ham Sandwich", Category = "Snack", Price = 30, LastUpdated = MenuDate },
        new FoodItem { StallId = 18, Name = "Egg / Ham Sandwich w/ Cheese", Category = "Snack", Price = 35, LastUpdated = MenuDate },
        new FoodItem { StallId = 18, Name = "Fewa", Category = "Snack", Price = 70, LastUpdated = MenuDate },
        new FoodItem { StallId = 18, Name = "Student Meal", Category = "Rice Meal", Price = 50, LastUpdated = MenuDate },
        new FoodItem { StallId = 18, Name = "Siomai Rice", Category = "Rice Meal", Price = 40, LastUpdated = MenuDate },
        new FoodItem { StallId = 18, Name = "Pancit Canton (Cup)", Category = "Snack", Price = 30, LastUpdated = MenuDate },
        new FoodItem { StallId = 18, Name = "Tusok-Tusok", Category = "Snack", Price = 20, LastUpdated = MenuDate },

        // --- STALL 21: Cup of Tea (StallId = 19) ---
        new FoodItem { StallId = 19, Name = "Steamed Big Siomai w/ Rice", Category = "Rice Meal", Price = 60, LastUpdated = MenuDate },
        new FoodItem { StallId = 19, Name = "Sisig Tofu w/ Rice", Category = "Rice Meal", Price = 65, LastUpdated = MenuDate },
        new FoodItem { StallId = 19, Name = "Chicken Teriyaki w/ Rice", Category = "Rice Meal", Price = 65, LastUpdated = MenuDate },
        new FoodItem { StallId = 19, Name = "Beef Tapa / Lechon Kawali / Crispy Sisig / Dinakdakan / Shawarma Rice", Category = "Rice Meal", Price = 70, LastUpdated = MenuDate },
        new FoodItem { StallId = 19, Name = "Belgian Waffle", Category = "Snack", Price = 60, LastUpdated = MenuDate },
        new FoodItem { StallId = 19, Name = "Lugaw Plain", Category = "Snack", Price = 35, LastUpdated = MenuDate },
        new FoodItem { StallId = 19, Name = "Lugaw w/ Egg", Category = "Snack", Price = 45, LastUpdated = MenuDate },
        new FoodItem { StallId = 19, Name = "Lugaw w/ Tokwa", Category = "Snack", Price = 50, LastUpdated = MenuDate },
        new FoodItem { StallId = 19, Name = "Lugaw w/ Laman", Category = "Snack", Price = 55, LastUpdated = MenuDate },
        new FoodItem { StallId = 19, Name = "Buddy Hot/Iced Coffee & Non-Coffee (Latte/Spanish/Mocha/Matcha/Choco)", Size = "Buddy", Category = "Drink", Price = 50, LastUpdated = MenuDate },
        new FoodItem { StallId = 19, Name = "Fruit Soda (Strawberry/Passion Fruit/Honey Peach/Kiwi/Lemon/Watermelon)", Category = "Drink", Price = 50, LastUpdated = MenuDate },
        new FoodItem { StallId = 19, Name = "Smoothie (Strawberry/Passion Fruit/Honey Peach/Mango Lemon/Lychee)", Category = "Drink", Price = 70, LastUpdated = MenuDate },
        new FoodItem { StallId = 19, Name = "Hot Coffee & Non-Coffee (Americano/Latte/Spanish/Caramel Macchiato/Matcha)", Category = "Drink", Price = 100, LastUpdated = MenuDate },
        new FoodItem { StallId = 19, Name = "Blended Refresher (Strawberry Acai/Mango Dragonfruit/Pink Lychee/Forest Berry)", Category = "Drink", Price = 100, LastUpdated = MenuDate },
        new FoodItem { StallId = 19, Name = "Iced Coffee & Non-Coffee (Spanish Latte/Salted Caramel/Brown Sugar/Matcha)", Category = "Drink", Price = 120, LastUpdated = MenuDate },
        new FoodItem { StallId = 19, Name = "Frappe (Javachip/Mocha/Tiramisu/Coffee Jelly/Matcha Cream/Strawberry Cream)", Category = "Drink", Price = 120, LastUpdated = MenuDate },
        new FoodItem { StallId = 19, Name = "Iced Barista Coffee (Pistachio/Peppermint Mocha/Tiramisu/Dirty Matcha/Seasalt)", Category = "Drink", Price = 150, LastUpdated = MenuDate },

        // --- STALL 22: Chickenlicious Fried Chicken (StallId = 20) ---
        new FoodItem { StallId = 20, Name = "1pc Chicken w/ Rice", Category = "Rice Meal", Price = 45, LastUpdated = MenuDate },
        new FoodItem { StallId = 20, Name = "1pc Chicken w/ Rice & Drinks", Category = "Rice Meal", Price = 65, LastUpdated = MenuDate },
        new FoodItem { StallId = 20, Name = "2pcs Chicken w/ Rice", Category = "Rice Meal", Price = 70, LastUpdated = MenuDate },
        new FoodItem { StallId = 20, Name = "2pcs Chicken w/ Rice & Drinks", Category = "Rice Meal", Price = 90, LastUpdated = MenuDate },
        new FoodItem { StallId = 20, Name = "Plain Rice", Category = "Rice Meal", Price = 10, LastUpdated = MenuDate },

        // --- STALL 23: Mirese Ann Caterings (StallId = 21) ---
        new FoodItem { StallId = 21, Name = "Fish Fillet w/ Rice", Category = "Rice Meal", Price = 40, LastUpdated = MenuDate },
        new FoodItem { StallId = 21, Name = "Chicken Poppers w/ Rice", Category = "Rice Meal", Price = 40, LastUpdated = MenuDate },
        new FoodItem { StallId = 21, Name = "Maling w/ Rice", Category = "Rice Meal", Price = 35, LastUpdated = MenuDate },
        new FoodItem { StallId = 21, Name = "Longganisa w/ Rice", Category = "Rice Meal", Price = 50, LastUpdated = MenuDate },
        new FoodItem { StallId = 21, Name = "Hungarian w/ Rice", Category = "Rice Meal", Price = 60, LastUpdated = MenuDate },
        new FoodItem { StallId = 21, Name = "Fried Tilapia w/ Rice", Category = "Rice Meal", Price = 90, LastUpdated = MenuDate },
        new FoodItem { StallId = 21, Name = "Fish Fillet (Ala Carte)", Category = "Dish", Price = 30, LastUpdated = MenuDate },
        new FoodItem { StallId = 21, Name = "Maling / Longganisa (Ala Carte)", Category = "Dish", Price = 35, LastUpdated = MenuDate },
        new FoodItem { StallId = 21, Name = "Hungarian (Ala Carte)", Category = "Dish", Price = 50, LastUpdated = MenuDate },
        new FoodItem { StallId = 21, Name = "Fried Tilapia (Ala Carte)", Category = "Dish", Price = 80, LastUpdated = MenuDate },
        new FoodItem { StallId = 21, Name = "Hotcake", Category = "Snack", Price = 30, LastUpdated = MenuDate },
        new FoodItem { StallId = 21, Name = "Bottled Water", Size = "Medium", Category = "Drink", Price = 20, LastUpdated = MenuDate },
        new FoodItem { StallId = 21, Name = "Bottled Water", Size = "Large", Category = "Drink", Price = 30, LastUpdated = MenuDate },
        new FoodItem { StallId = 21, Name = "Softdrinks", Category = "Drink", Price = 25, LastUpdated = MenuDate },

        // --- STALL 24: David's Wings (StallId = 22) ---
        new FoodItem { StallId = 22, Name = "Rice Bowl Boneless Chicken", Category = "Rice Meal", Price = 65, LastUpdated = MenuDate },
        new FoodItem { StallId = 22, Name = "Chicken Wings (2pcs) w/ Rice", Category = "Rice Meal", Price = 75, LastUpdated = MenuDate },
        new FoodItem { StallId = 22, Name = "Chicken Wings (4pcs) w/ Rice", Category = "Rice Meal", Price = 139, LastUpdated = MenuDate },
        new FoodItem { StallId = 22, Name = "Chicken Ala-Carte (6pcs)", Category = "Dish", Price = 205, LastUpdated = MenuDate },
        new FoodItem { StallId = 22, Name = "Chicken Ala-Carte (8pcs)", Category = "Dish", Price = 270, LastUpdated = MenuDate },
        new FoodItem { StallId = 22, Name = "Chicken Ala-Carte (12pcs)", Category = "Dish", Price = 400, LastUpdated = MenuDate },
        new FoodItem { StallId = 22, Name = "Iced Coffee Series", Category = "Drink", Price = 39, LastUpdated = MenuDate },
        new FoodItem { StallId = 22, Name = "Latte Series (Spanish/Matcha/Choco/Strawberry/Blueberry)", Category = "Drink", Price = 49, LastUpdated = MenuDate },
        new FoodItem { StallId = 22, Name = "Milktea Series (Wintermelon/Okinawa/Cookies & Cream/Choco/Avocado)", Category = "Drink", Price = 39, LastUpdated = MenuDate },
        new FoodItem { StallId = 22, Name = "Fruit Series (Lychee/Strawberry/Green Apple/Passion Fruit/Blueberry)", Category = "Drink", Price = 39, LastUpdated = MenuDate },
        new FoodItem { StallId = 22, Name = "Frappe (Mocha Java Chip/Choco/Cookies & Cream/Matcha)", Category = "Drink", Price = 69, LastUpdated = MenuDate },

        // --- STALL 25: Prutas Con Yelo (StallId = 23) & Mama Thess Food Corner (StallId = 24) ---
        new FoodItem { StallId = 23, Name = "Flavored Drinks (Mango/Lemon Iced Tea, Lychee/Green Apple/Strawberry Mogu)", Category = "Drink", Price = 25, LastUpdated = MenuDate },
        new FoodItem { StallId = 23, Name = "Mango Tapioca / Milo Cream-O / C2 Apple", Category = "Drink", Price = 35, LastUpdated = MenuDate },
        new FoodItem { StallId = 24, Name = "Burger Steak w/ Rice", Category = "Rice Meal", Price = 45, LastUpdated = MenuDate },
        new FoodItem { StallId = 24, Name = "Chicken Cordon Bleu w/ Rice", Category = "Rice Meal", Price = 60, LastUpdated = MenuDate },
        new FoodItem { StallId = 24, Name = "Boneless Chicken w/ Rice (Flavored)", Category = "Rice Meal", Price = 65, LastUpdated = MenuDate },
        new FoodItem { StallId = 24, Name = "Chicken Katsudon w/ Rice", Category = "Rice Meal", Price = 65, LastUpdated = MenuDate },
        new FoodItem { StallId = 24, Name = "Sizzling Sisig w/ Rice", Category = "Rice Meal", Price = 65, LastUpdated = MenuDate },
        new FoodItem { StallId = 24, Name = "Hungarian w/ Rice", Category = "Rice Meal", Price = 65, LastUpdated = MenuDate },
        new FoodItem { StallId = 24, Name = "Tonkatsu w/ Rice", Category = "Rice Meal", Price = 70, LastUpdated = MenuDate },
        new FoodItem { StallId = 24, Name = "2pcs Burger Steak w/ Rice", Category = "Rice Meal", Price = 70, LastUpdated = MenuDate },
        new FoodItem { StallId = 24, Name = "BBQ Liempo w/ Rice", Category = "Rice Meal", Price = 75, LastUpdated = MenuDate },
        new FoodItem { StallId = 24, Name = "Bottled Water", Size = "Medium", Category = "Drink", Price = 20, LastUpdated = MenuDate },
        new FoodItem { StallId = 24, Name = "Bottled Water", Size = "Large", Category = "Drink", Price = 35, LastUpdated = MenuDate },

        // --- STALL 26: Donjon (StallId = 25) ---
        new FoodItem { StallId = 25, Name = "Silog Meals w/ Soup (Longadog/Chicken Poppers/Siomai/Sharkfin/Shanghai)", Category = "Rice Meal", Price = 75, LastUpdated = MenuDate },
        new FoodItem { StallId = 25, Name = "Beef Burrito", Category = "Snack", Price = 75, LastUpdated = MenuDate },
        new FoodItem { StallId = 25, Name = "Yang Chow w/ Toppings (B1T1)", Category = "Rice Meal", Price = 59, LastUpdated = MenuDate },
        new FoodItem { StallId = 25, Name = "Flavored Fries", Size = "Small", Category = "Snack", Price = 35, LastUpdated = MenuDate },
        new FoodItem { StallId = 25, Name = "Flavored Fries", Size = "Medium", Category = "Snack", Price = 50, LastUpdated = MenuDate },
        new FoodItem { StallId = 25, Name = "Flavored Fries", Size = "Large", Category = "Snack", Price = 65, LastUpdated = MenuDate },
        new FoodItem { StallId = 25, Name = "Cheese Stick", Category = "Snack", Price = 25, LastUpdated = MenuDate },
        new FoodItem { StallId = 25, Name = "Kikiam", Category = "Snack", Price = 35, LastUpdated = MenuDate },
        new FoodItem { StallId = 25, Name = "Corndog", Category = "Snack", Price = 35, LastUpdated = MenuDate },
        new FoodItem { StallId = 25, Name = "Macaroni", Category = "Snack", Price = 45, LastUpdated = MenuDate },
        new FoodItem { StallId = 25, Name = "Brewed Cafe Latte", Category = "Drink", Price = 45, LastUpdated = MenuDate },
        new FoodItem { StallId = 25, Name = "Fresh Mango Graham Shake", Category = "Drink", Price = 45, LastUpdated = MenuDate },
        new FoodItem { StallId = 25, Name = "Milo Shake", Category = "Drink", Price = 45, LastUpdated = MenuDate },
        new FoodItem { StallId = 25, Name = "Fruit Soda", Category = "Drink", Price = 35, LastUpdated = MenuDate },
        new FoodItem { StallId = 25, Name = "Iced Milo", Category = "Drink", Price = 30, LastUpdated = MenuDate },
        new FoodItem { StallId = 25, Name = "Gulaman", Category = "Drink", Price = 30, LastUpdated = MenuDate },
        new FoodItem { StallId = 25, Name = "Softdrinks", Category = "Drink", Price = 25, LastUpdated = MenuDate },
        new FoodItem { StallId = 25, Name = "C2", Category = "Drink", Price = 25, LastUpdated = MenuDate },
        new FoodItem { StallId = 25, Name = "Bottled Water", Size = "Medium", Category = "Drink", Price = 20, LastUpdated = MenuDate },
        new FoodItem { StallId = 25, Name = "Bottled Water", Size = "Large", Category = "Drink", Price = 35, LastUpdated = MenuDate },

        // --- STALL 27: Varda (StallId = 26) & Chkn Chop (StallId = 27) ---
        new FoodItem { StallId = 26, Name = "Burger Pounder", Category = "Snack", Price = 65, LastUpdated = MenuDate },
        new FoodItem { StallId = 26, Name = "Terror Prof Pounder", Category = "Snack", Price = 85, LastUpdated = MenuDate },
        new FoodItem { StallId = 26, Name = "Dean's Burger", Category = "Snack", Price = 95, LastUpdated = MenuDate },
        new FoodItem { StallId = 26, Name = "RK's Burger", Category = "Snack", Price = 110, LastUpdated = MenuDate },
        new FoodItem { StallId = 26, Name = "Campus Crush Burger", Category = "Snack", Price = 110, LastUpdated = MenuDate },
        new FoodItem { StallId = 27, Name = "Hotdog Sandwich", Category = "Snack", Price = 65, LastUpdated = MenuDate },
        new FoodItem { StallId = 27, Name = "Cheesy Sausage", Category = "Snack", Price = 95, LastUpdated = MenuDate },
        new FoodItem { StallId = 27, Name = "Bacsilog", Category = "Rice Meal", Price = 95, LastUpdated = MenuDate },
        new FoodItem { StallId = 27, Name = "Zipfries", Category = "Snack", Price = 55, LastUpdated = MenuDate },
        new FoodItem { StallId = 27, Name = "Wedges Fries", Category = "Snack", Price = 50, LastUpdated = MenuDate },
        new FoodItem { StallId = 27, Name = "Skin-on Fries", Category = "Snack", Price = 50, LastUpdated = MenuDate },
        new FoodItem { StallId = 27, Name = "Squared Waffle Hashbrown", Category = "Snack", Price = 20, LastUpdated = MenuDate },
        new FoodItem { StallId = 27, Name = "Triangle Hashbrown", Category = "Snack", Price = 30, LastUpdated = MenuDate },
    };

    public static void SeedDatabase(ApplicationDbContext context, IConfiguration? configuration = null)
    {
        if (!context.Stalls.Any())
        {
            var stallsToInsert = Stalls.Select(s => new Stall
            {
                Name = s.Name,
                StallNumber = s.StallNumber,
                IsOpen = s.IsOpen
            }).ToList();

            context.Stalls.AddRange(stallsToInsert);
            context.SaveChanges();
        }

        if (!context.FoodItems.Any())
        {
            var dbStallsByOldId = Stalls.ToDictionary(
                old => old.StallId,
                old => context.Stalls.First(db => db.Name == old.Name).StallId
            );

            var itemsToInsert = Items.Select(i => new FoodItem
            {
                StallId = dbStallsByOldId[i.StallId],
                Name = i.Name,
                Size = i.Size,
                Category = i.Category,
                Price = i.Price,
                IsAvailable = i.IsAvailable,
                LastUpdated = i.LastUpdated
            }).ToList();

            context.FoodItems.AddRange(itemsToInsert);
            context.SaveChanges();

            // Update old Rice categories to Rice Meal
            var oldRiceItems = context.FoodItems
                .Where(f => f.Category == "Rice")
                .ToList();

            foreach (var item in oldRiceItems)
            {
                item.Category = "Rice Meal";
            }

            context.SaveChanges();
        }
    
        // Premade admin account: credentials come from configuration (SeedAdmin section),
        // not from source code. If they are not configured, no admin is created.
        var adminEmail = configuration?["SeedAdmin:Email"];
        var adminPassword = configuration?["SeedAdmin:Password"];

        if (!string.IsNullOrWhiteSpace(adminEmail) &&
            !string.IsNullOrWhiteSpace(adminPassword) &&
            !context.Users.Any(u => u.Email == adminEmail))
        {
            var admin = new User
            {
                FullName = "BudDyMeal Administrator",
                Email = adminEmail,
                Role = "Admin"
            };

            var passwordHasher = new PasswordHasher<User>();
            admin.PasswordHash = passwordHasher.HashPassword(admin, adminPassword);

            context.Users.Add(admin);
            context.SaveChanges();
        }
    }
}
