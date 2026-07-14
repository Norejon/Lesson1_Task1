public static class PriceCalculator
{
    public static decimal CalculatePrice(ProductDto product, IDiscountStrategy discount)
    {
        return discount.ApplyDiscount(product.Price);
    }
    public static void PrintReceipt(ProductDto product, IDiscountStrategy discount)
    {
        decimal finalPrice = CalculatePrice(product, discount);
        Console.WriteLine($"Товар: {product.Name}");
        Console.WriteLine($"Початкова ціна: ${product.Price}");
        Console.WriteLine($"Знижка: {discount.Description}");
        Console.WriteLine($"Фінальна ціна: ${finalPrice}");
        Console.WriteLine(new string('-', 30));
    }
}
