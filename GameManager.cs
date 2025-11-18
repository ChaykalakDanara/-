using System;

namespace PizzaGame
{
    public class GameManager
    {
        public decimal Money { get; set; }
        public double Rating { get; set; }
        public int Day { get; set; }
        public Inventory Inventory { get; set; }

        public GameManager()
        {
            Money = 500;
            Rating = 5.0;
            Day = 1;
            Inventory = new Inventory();
        }

        public void StartDay()
        {
            Console.WriteLine("=== ДЕНЬ " + Day + " ===");
            Console.WriteLine("Денег: " + Money + " руб. | Рейтинг: " + Rating.ToString("0.0"));
            Console.WriteLine();

            AddNewIngredientForDay();
        }

        private void AddNewIngredientForDay()
        {
            string newIngredient = "";
            if (Day == 1) newIngredient = "Сыр";
            else if (Day == 2) newIngredient = "Пепперони";
            else if (Day == 3) newIngredient = "Грибы";
            else if (Day == 4) newIngredient = "Маслины";
            else if (Day == 5) newIngredient = "Соус песто";
            else if (Day == 6) newIngredient = "Лук";
            else if (Day == 7) newIngredient = "Сладкий перец";
            else if (Day == 8) newIngredient = "Сосиски";
            else if (Day == 9) newIngredient = "Баклажан";
            else if (Day == 10) newIngredient = "Ветчина";
            else if (Day == 11) newIngredient = "Анчоус";
            else if (Day == 12) newIngredient = "Ананас";
            else if (Day == 13) newIngredient = "Базилик";
            else if (Day == 14) newIngredient = "Бекон";
            else if (Day == 15) newIngredient = "Пшеничное тесто";

            if (newIngredient != "")
            {
                decimal cost = GetIngredientCost(newIngredient);
                Inventory.AddIngredient(new Ingredient(newIngredient, cost));
                Console.WriteLine("У вас разблокировался новый ингредиент: " + newIngredient + "!");
            }
        }

        private decimal GetIngredientCost(string ingredient)
        {
            if (ingredient == "Сыр") return 50;
            else if (ingredient == "Пепперони") return 80;
            else if (ingredient == "Грибы") return 40;
            else if (ingredient == "Маслины") return 60;
            else if (ingredient == "Соус песто") return 70;
            else if (ingredient == "Лук") return 20;
            else if (ingredient == "Сладкий перец") return 35;
            else if (ingredient == "Сосиски") return 65;
            else if (ingredient == "Баклажан") return 45;
            else if (ingredient == "Ветчина") return 90;
            else if (ingredient == "Анчоус") return 120;
            else if (ingredient == "Ананас") return 55;
            else if (ingredient == "Базилик") return 30;
            else if (ingredient == "Бекон") return 100;
            else if (ingredient == "Пшеничное тесто") return 40;
            else return 50;
        }
    }
}