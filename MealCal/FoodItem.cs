using System;
using System.Collections.Generic;
using System.Text;

namespace MealCal
{
    public class FoodItem
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Calories { get; set; }

        // Creates a food item with its name, price and calories.
        public FoodItem(string name, decimal price, int calories)
        {
            Name = name;
            Price = price;
            Calories = calories;
        }
    }
}