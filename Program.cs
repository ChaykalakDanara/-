using System;

namespace PizzaGame
{
    class Program
    {
        static GameManager game = new GameManager();
        static Customer currentCustomer;

        static void Main(string[] args)
        {
            InitializeGame();

            while (true)
            {
                game.StartDay();
                ShowCustomer();
                ShowMainMenu();
            }
        }

        static void InitializeGame()
        {
            string[] ingredients = { "Тесто", "Томатный соус", "Сыр" };
            var order = new Order(
                "Привет! Мне нужна простая сырная пицца",
                ingredients,
                200
            );
            currentCustomer = new Customer("1", order);
        }

        static void ShowCustomer()
        {
            currentCustomer.DisplayOrder();
        }

        static void ShowMainMenu()
        {
            Console.WriteLine();
            Console.WriteLine("Доступные действия:");
            Console.WriteLine("1. Приготовить новую пиццу");
            Console.WriteLine("2. Посмотреть рецепты");
            Console.WriteLine("3. Купить улучшения");
            Console.WriteLine("4. Завершить день");
            Console.WriteLine();
            Console.Write("Выбор: ");

            string choice = Console.ReadLine();
            ProcessMainMenu(choice);
        }

        static void ProcessMainMenu(string choice)
        {
            if (choice == "1")
                CookPizza();
            else if (choice == "2")
                game.Inventory.ShowIngredients();
            else if (choice == "3")
                Console.WriteLine("Магазин улучшений пока в разработке!");
            else if (choice == "4")
                EndDay();
            else
                Console.WriteLine("Неверный выбор!");
        }

        static void CookPizza()
        {
            Pizza pizza = new Pizza();
            bool cooking = true;

            while (cooking)
            {
                pizza.DisplayPizza();
                ShowCookingMenu();

                string choice = Console.ReadLine();
                cooking = ProcessCookingMenu(choice, pizza);
            }
        }

        static void ShowCookingMenu()
        {
            Console.WriteLine();
            Console.WriteLine("Выберите действие:");
            Console.WriteLine("1. Нанести соус");
            Console.WriteLine("2. Посыпать сыр");
            Console.WriteLine("3. Добавить топпинг");
            Console.WriteLine("4. Испечь пиццу");
            Console.WriteLine("5. Отменить заказ");
            Console.WriteLine();
            Console.Write("Выбор: ");
        }

        static bool ProcessCookingMenu(string choice, Pizza pizza)
        {
            if (choice == "1")
            {
                AddSauce(pizza);
                return true;
            }
            else if (choice == "2")
            {
                pizza.AddCheese();
                Console.WriteLine("Сыр добавлен!");
                return true;
            }
            else if (choice == "3")
            {
                AddTopping(pizza);
                return true;
            }
            else if (choice == "4")
            {
                return BakePizza(pizza);
            }
            else if (choice == "5")
            {
                Console.WriteLine("Заказ отменен!");
                return false;
            }
            else
            {
                Console.WriteLine("Неверный выбор!");
                return true;
            }
        }

        static void AddSauce(Pizza pizza)
        {
            Console.WriteLine("Выберите соус:");
            Console.WriteLine("1. Томатный (25 руб.)");
            Console.WriteLine("2. Песто (70 руб.)");
            Console.Write("Выбор: ");

            string sauceChoice = Console.ReadLine();
            if (sauceChoice == "1")
                pizza.AddSauce("Томатный");
            else
                pizza.AddSauce("Песто");
            Console.WriteLine("Соус нанесен!");
        }

        static void AddTopping(Pizza pizza)
        {
            Ingredient[] available = game.Inventory.GetAvailableIngredients();
            int toppingCount = 0;
            for (int i = 0; i < available.Length; i++)
            {
                if (available[i].Name != "Тесто" && available[i].Name != "Томатный соус")
                    toppingCount++;
            }

            Console.WriteLine();
            Console.WriteLine("Выберите топпинг:");
            int index = 1;
            for (int i = 0; i < available.Length; i++)
            {
                if (available[i].Name != "Тесто" && available[i].Name != "Томатный соус")
                {
                    Console.WriteLine(index + ". " + available[i].Name + " (" + available[i].Cost + " руб.)");
                    index++;
                }
            }
            Console.Write("Выбор: ");

            if (int.TryParse(Console.ReadLine(), out int choice) && choice > 0 && choice <= toppingCount)
            {
                index = 0;
                for (int i = 0; i < available.Length; i++)
                {
                    if (available[i].Name != "Тесто" && available[i].Name != "Томатный соус")
                    {
                        if (index == choice - 1)
                        {
                            pizza.AddTopping(available[i].Name);
                            Console.WriteLine(available[i].Name + " добавлен!");
                            break;
                        }
                        index++;
                    }
                }
            }
            else
            {
                Console.WriteLine("Неверный выбор!");
            }
        }

        static bool BakePizza(Pizza pizza)
        {
            pizza.Bake();
            Console.WriteLine("Пицца испечена!");

            string message;
            bool orderCorrect = currentCustomer.CheckPizza(pizza, out message);
            CompleteOrder(pizza, orderCorrect, message);

            return false;
        }

        static void CompleteOrder(Pizza pizza, bool orderCorrect, string message)
        {
            Console.WriteLine();
            if (orderCorrect)
            {
                Console.WriteLine("Клиент: " + message);
                Console.WriteLine("Клиент: Спасибо за хорошую пиццу!");

                decimal profit = currentCustomer.CurrentOrder.Price - pizza.CurrentCost;
                game.Money = game.Money + profit;

                if (game.Rating < 5.0)
                {
                    game.Rating = game.Rating + 0.1;
                    if (game.Rating > 5.0)
                        game.Rating = 5.0;
                }

                Console.WriteLine("+ " + currentCustomer.CurrentOrder.Price + " руб.");
                Console.WriteLine("+ 0.1 к рейтингу");

                Console.WriteLine();
                Console.WriteLine("Ингредиенты использованы:");
                Console.WriteLine("- Тесто: -30 руб.");
                if (pizza.Sauce == "Томатный")
                    Console.WriteLine("- Соус: -25 руб.");
                else
                    Console.WriteLine("- Соус: -70 руб.");
                if (pizza.CheeseAdded) Console.WriteLine("- Сыр: -50 руб.");

                for (int i = 0; i < pizza.Toppings.Length; i++)
                {
                    if (pizza.Toppings[i] != null)
                    {
                        decimal cost = pizza.GetToppingCost(pizza.Toppings[i]);
                        Console.WriteLine("- " + pizza.Toppings[i] + ": -" + cost + " руб.");
                    }
                }
                Console.WriteLine("Чистая прибыль: " + profit + " руб.");

                Console.WriteLine();
                Console.WriteLine("Ты молодец, до завтра!");
                Console.WriteLine("Нажмите любую клавишу для перехода к следующему дню...");
                Console.ReadKey();

                EndDay();
            }
            else
            {
                Console.WriteLine("Клиент: " + message);
                Console.WriteLine("Плохой отзыв! -0.3 к рейтингу");
                game.Rating = game.Rating - 0.3;
                if (game.Rating < 0) game.Rating = 0;

                Console.WriteLine();
                Console.WriteLine("Нажмите любую клавишу для продолжения...");
                Console.ReadKey();
            }
        }

        static void EndDay()
        {
            game.Day++;
            Console.WriteLine("День " + (game.Day - 1) + " завершен! Переходим к следующему дню...");
            Console.WriteLine("Нажмите любую клавишу для продолжения...");
            Console.ReadKey();
            Console.Clear();

            CreateNewCustomerForDay();
        }

        static void CreateNewCustomerForDay()
        {
            string[] baseIngredients = { "Тесто", "Томатный соус", "Сыр" };

            Ingredient[] allIngredients = game.Inventory.GetAvailableIngredients();
            string newIngredient = "";

            for (int i = allIngredients.Length - 1; i >= 0; i--)
            {
                if (allIngredients[i] != null)
                {
                    string name = allIngredients[i].Name;
                    if (name != "Тесто" && name != "Томатный соус" && name != "Сыр")
                    {
                        newIngredient = name;
                        break;
                    }
                }
            }

            Order order;

            if (newIngredient != "")
            {
                string[] ingredients = new string[4];
                ingredients[0] = "Тесто";
                ingredients[1] = "Томатный соус";
                ingredients[2] = "Сыр";
                ingredients[3] = newIngredient;

                string description = "Можно мне пиццу с добавлением " + GetIngredientNameInCase(newIngredient) + "?";

                decimal price = 200;
                Ingredient ingredientObj = game.Inventory.GetIngredient(newIngredient);
                if (ingredientObj != null)
                    price = price + ingredientObj.Cost;

                order = new Order(description, ingredients, price);
            }
            else
            {
                order = new Order("Дайте мне самую простую пиццу!", baseIngredients, 200);
            }

            currentCustomer = new Customer(game.Day.ToString(), order);
        }

        static string GetIngredientNameInCase(string ingredient)
        {
            if (ingredient == "Пепперони") return "пепперони";
            else if (ingredient == "Грибы") return "грибов";
            else if (ingredient == "Маслины") return "маслин";
            else if (ingredient == "Соус песто") return "соуса песто";
            else if (ingredient == "Лук") return "лука";
            else if (ingredient == "Сладкий перец") return "сладкого перца";
            else if (ingredient == "Сосиски") return "сосисок";
            else if (ingredient == "Баклажан") return "баклажана";
            else if (ingredient == "Ветчина") return "ветчины";
            else if (ingredient == "Анчоус") return "анчоусов";
            else if (ingredient == "Ананас") return "ананасов";
            else if (ingredient == "Базилик") return "базилика";
            else if (ingredient == "Бекон") return "бекона";
            else if (ingredient == "Пшеничное тесто") return "пшеничного теста";
            else if (ingredient == "Сыр") return "сыра";
            else return ingredient.ToLower();
        }
    }
}