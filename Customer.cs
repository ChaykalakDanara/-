using System;

namespace PizzaGame
{
    public class Customer
    {
        public string Name;
        public Order CurrentOrder;

        public Customer(string name, Order order)
        {
            Name = name;
            CurrentOrder = order;
        }

        public void DisplayOrder()
        {
            Console.WriteLine();
            Console.WriteLine("Клиент #" + Name + ": " + CurrentOrder.Description);
        }

        public bool CheckPizza(Pizza pizza, out string message)
        {
            if (!pizza.IsBaked)
            {
                message = "Пицца не испечена!";
                return false;
            }

            for (int i = 0; i < CurrentOrder.RequiredIngredients.Length; i++)
            {
                string required = CurrentOrder.RequiredIngredients[i];

                if (required == "Сыр")
                {
                    if (!pizza.CheeseAdded)
                    {
                        message = "Где сыр? Я просил сырную пиццу!";
                        return false;
                    }
                }
                else if (required == "Томатный соус")
                {
                    if (pizza.Sauce != "Томатный")
                    {
                        message = "Я хотел томатный соус!";
                        return false;
                    }
                }
                else if (required == "Пепперони")
                {
                    if (!pizza.HasTopping("Пепперони"))
                    {
                        message = "Где моя начинка с пепперони?";
                        return false;
                    }
                }
                else if (required == "Грибы")
                {
                    if (!pizza.HasTopping("Грибы"))
                    {
                        message = "Где моя начинка с грибами?";
                        return false;
                    }
                }
                else if (required == "Маслины")
                {
                    if (!pizza.HasTopping("Маслины"))
                    {
                        message = "Где моя начинка с маслинами?";
                        return false;
                    }
                }
                else if (required == "Соус песто")
                {
                    if (pizza.Sauce != "Песто")
                    {
                        message = "Я просил соус песто!";
                        return false;
                    }
                }
                else if (required == "Лук")
                {
                    if (!pizza.HasTopping("Лук"))
                    {
                        message = "Где моя начинка с луком?";
                        return false;
                    }
                }
                else if (required == "Сладкий перец")
                {
                    if (!pizza.HasTopping("Сладкий перец"))
                    {
                        message = "Где моя начинка со сладким перцем?";
                        return false;
                    }
                }
                else if (required == "Сосиски")
                {
                    if (!pizza.HasTopping("Сосиски"))
                    {
                        message = "Где моя начинка с сосисками?";
                        return false;
                    }
                }
                else if (required == "Баклажан")
                {
                    if (!pizza.HasTopping("Баклажан"))
                    {
                        message = "Где моя начинка с баклажаном?";
                        return false;
                    }
                }
                else if (required == "Ветчина")
                {
                    if (!pizza.HasTopping("Ветчина"))
                    {
                        message = "Где моя начинка с ветчиной?";
                        return false;
                    }
                }
                else if (required == "Анчоус")
                {
                    if (!pizza.HasTopping("Анчоус"))
                    {
                        message = "Где моя начинка с анчоусами?";
                        return false;
                    }
                }
                else if (required == "Ананас")
                {
                    if (!pizza.HasTopping("Ананас"))
                    {
                        message = "Где моя начинка с ананасами?";
                        return false;
                    }
                }
                else if (required == "Базилик")
                {
                    if (!pizza.HasTopping("Базилик"))
                    {
                        message = "Где моя начинка с базиликом?";
                        return false;
                    }
                }
                else if (required == "Бекон")
                {
                    if (!pizza.HasTopping("Бекон"))
                    {
                        message = "Где моя начинка с беконом?";
                        return false;
                    }
                }
                else if (required == "Пшеничное тесто")
                {
                    if (!pizza.HasTopping("Пшеничное тесто"))
                    {
                        message = "Я просил пшеничное тесто!";
                        return false;
                    }
                }
            }
            message = "Отлично! Спасибо!";
            return true;
        }
    }
}