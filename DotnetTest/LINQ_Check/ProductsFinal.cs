
using LINQ_Check.Models;

public class ProductsFinal
{
    public static void Main()
    {
        var myProduct = new ProductDto { Id = 1, Name = "Мікрохвильовка", Category = "Побутові прилади", Price = 2889.99m };
        var laptop = new ProductDto { Id = 1, Name = "Ноутбук", Category = "Електроніка", Price = 24000m };
        var water = new ProductDto { Id = 2, Name = "Мінералка", Category = "Харчові продукти", Price = 15m };
        var keyboard = new ProductDto { Id = 3, Name = "Клавіатура", Category = "Електроніка", Price = 1500m };

        IShippingMethod chosenShipping = DetermineShipping(myProduct);

        Console.WriteLine($"Спосіб доставки: {chosenShipping.Name} (Ціна: ${chosenShipping.Cost}, Дні: {chosenShipping.EstimatedDays})");
        Console.WriteLine(new string('-', 30));

        List<IDiscountStrategy> discounts = new List<IDiscountStrategy>
        {
            new NoDiscount(),
            new PercentageDiscount(22),
            new FixedAmountDiscount(10)
        };

        foreach (var discount in discounts)
        {
            PriceCalculator.PrintReceipt(myProduct, discount);
        }


        Console.WriteLine("\n=== ЗАДАЧА 4 ===");

        List<Order> orders = new List<Order>
        {
            new Order { Product = laptop, Discount = new PercentageDiscount(10), Shipping = DetermineShipping(laptop) },
            new Order { Product = water, Discount = new NoDiscount(), Shipping = DetermineShipping(water) },
            new Order { Product = keyboard, Discount = new FixedAmountDiscount(200), Shipping = new ExpressShipping() },
            new Order { Product = myProduct, Discount = new PercentageDiscount(22), Shipping = DetermineShipping(myProduct) },
            new Order { Product = water, Discount = new NoDiscount(), Shipping = new ExpressShipping() }
        };

        var mostExpensiveOrder = orders.MaxBy(o => o.GetTotal());

        if (mostExpensiveOrder != null)
        {
            Console.WriteLine($"Найдорожче замовлення: {mostExpensiveOrder.Product.Name}");
            Console.WriteLine($"Обрана знижка: {mostExpensiveOrder.Discount.Description}");
            Console.WriteLine($"Обрана доставка: {mostExpensiveOrder.Shipping.Name} (${mostExpensiveOrder.Shipping.Cost})");
            Console.WriteLine($"Фінальна сума замовлення (GetTotal): ${mostExpensiveOrder.GetTotal()}");
        }
        Console.WriteLine(new string('-', 30));
    }

    public static IShippingMethod DetermineShipping(ProductDto product)
    {
        if (product.Price >= 100m)
        {
            return new FreeShipping();
        }
        else
        {
            return new StandardShipping();
        }
    }
}

//4b
// Ми б просто добавили ще один клас і унаслыдувались від IShippingMethod.
// Якби доставка була реалізована через звичайний enum зі switch-конструкцією, тоді при додаванні 
// нового варіанту нам довелось б модифікувати сам клас Order ,дописувати нове значення в enum та новий блок кейсу 
// всередину методу GetTotal() для розрахунку вартості.
