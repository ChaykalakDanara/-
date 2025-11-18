using System;

namespace PizzaGame
{
    public class Pizza
    {
        public bool DoughReady;
        public string Sauce;
        public bool CheeseAdded;
        public string[] Toppings;
        public bool IsBaked;
        public decimal CurrentCost;
        private int toppingCount;

        public Pizza()
        {
            DoughReady = true;
            Sauce = "";
            CheeseAdded = false;
            Toppings = new string[15];
            toppingCount = 0;
            IsBaked = false;
            CurrentCost = 100;
        }

        public void AddSauce(string sauceType)
        {
            Sauce = sauceType;
            if (sauceType == "Томатный")
                CurrentCost = CurrentCost + 25;
            else
                CurrentCost = CurrentCost + 70;
        }

        public void AddCheese()
        {
            CheeseAdded = true;
            CurrentCost = CurrentCost + 50;
        }

        public void AddTopping(string topping)
        {
            if (toppingCount < Toppings.Length)
            {
                Toppings[toppingCount] = topping;
                toppingCount++;
                CurrentCost = CurrentCost + GetToppingCost(topping);
            }
        }

        public void Bake()
        {
            IsBaked = true;
        }

        public decimal GetToppingCost(string topping)
        {
            if (topping == "Пепперони") return 80;
            else if (topping == "Грибы") return 40;
            else if (topping == "Маслины") return 60;
            else if (topping == "Соус песто") return 70;
            else if (topping == "Лук") return 20;
            else if (topping == "Сладкий перец") return 35;
            else if (topping == "Сосиски") return 65;
            else if (topping == "Баклажан") return 45;
            else if (topping == "Ветчина") return 90;
            else if (topping == "Анчоус") return 120;
            else if (topping == "Ананас") return 55;
            else if (topping == "Базилик") return 30;
            else if (topping == "Бекон") return 100;
            else if (topping == "Пшеничное тесто") return 40;
            else if (topping == "Сыр") return 50;
            else return 50;
        }

        public bool HasTopping(string topping)
        {
            for (int i = 0; i < toppingCount; i++)
            {
                if (Toppings[i] == topping)
                    return true;
            }
            return false;
        }

        public void DisplayPizza()
        {
            Console.WriteLine();
            Console.WriteLine("=== ПРИГОТОВЛЕНИЕ ПИЦЦЫ ===");

            string doughStatus = "";
            if (DoughReady)
                doughStatus = "Готово";
            else
                doughStatus = "Не готово";
            Console.WriteLine("Тесто: [" + doughStatus + "]");

            string sauceStatus = "";
            if (Sauce == "")
                sauceStatus = "Не нанесен";
            else
                sauceStatus = Sauce;
            Console.WriteLine("Соус: [" + sauceStatus + "]");

            string cheeseStatus = "";
            if (CheeseAdded)
                cheeseStatus = "Добавлен";
            else
                cheeseStatus = "Не добавлен";
            Console.WriteLine("Сыр: [" + cheeseStatus + "]");

            string toppingsText = "";
            for (int i = 0; i < toppingCount; i++)
            {
                toppingsText = toppingsText + Toppings[i] + ", ";
            }
            if (toppingsText.Length > 0)
                toppingsText = toppingsText.Remove(toppingsText.Length - 2);

            Console.WriteLine("Топпинги: " + toppingsText);
            Console.WriteLine();
            Console.WriteLine("Текущая стоимость: " + CurrentCost + " руб.");
        }
    }
}