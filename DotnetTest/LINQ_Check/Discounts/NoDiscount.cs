public sealed class NoDiscount : IDiscountStrategy
{
    public decimal ApplyDiscount(decimal originalDiscount)
    {
        return originalDiscount;
    }
    public string Description => "No discount";
}