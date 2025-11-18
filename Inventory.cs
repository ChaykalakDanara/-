using System;

namespace PizzaGame
{
    public class Inventory
    {
        private Ingredient[] ingredients;
        private int ingredientCount;

        public Inventory()
        {
            ingredients = new Ingredient[20];
            ingredientCount = 2;
            ingredients[0] = new Ingredient("Тесто", 30);
            ingredients[1] = new Ingredient("Томатный соус", 25);
        }

        public Ingredient GetIngredient(string name)
        {
            for (int i = 0; i < ingredientCount; i++)
            {
                if (ingredients[i].Name == name)
                    return ingredients[i];
            }
            return null;
        }

        public void AddIngredient(Ingredient newIngredient)
        {
            for (int i = 0; i < ingredientCount; i++)
            {
                if (ingredients[i].Name == newIngredient.Name)
                    return;
            }

            if (ingredientCount < ingredients.Length)
            {
                ingredients[ingredientCount] = newIngredient;
                ingredientCount++;
            }
        }

        public Ingredient[] GetAvailableIngredients()
        {
            Ingredient[] available = new Ingredient[ingredientCount];
            for (int i = 0; i < ingredientCount; i++)
            {
                available[i] = ingredients[i];
            }
            return available;
        }

        public void ShowIngredients()
        {
            Console.WriteLine();
            Console.WriteLine("Доступные ингредиенты:");
            for (int i = 0; i < ingredientCount; i++)
            {
                Console.WriteLine("- " + ingredients[i].Name + ": " + ingredients[i].Cost + " руб.");
            }
        }
    }
}