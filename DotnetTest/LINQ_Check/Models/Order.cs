namespace LINQ_Check.Models
{
    public sealed class Order
    {
        public required ProductDto Product { get; init; }
        public required IDiscountStrategy Discount { get; init; }
        public required IShippingMethod Shipping { get; init; }

        public decimal GetTotal()
        {
            decimal discountedPrice = Discount.ApplyDiscount(Product.Price);

            return discountedPrice + Shipping.Cost;
        }
    }
}