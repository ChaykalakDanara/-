namespace PizzaGame
{
    public class Order
    {
        public string Description;
        public string[] RequiredIngredients;
        public decimal Price;

        public Order(string description, string[] ingredients, decimal price)
        {
            Description = description;
            RequiredIngredients = ingredients;
            Price = price;
        }
    }
}