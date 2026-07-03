public sealed class FixedAmountDiscount : IDiscountStrategy
{
    private readonly decimal _amount;

    public FixedAmountDiscount(decimal amount)
    {
        _amount = amount;
    }

    public string Description => $"{_amount}$ off";

    public decimal ApplyDiscount(decimal originalPrice)
    {
        decimal discountedPrice = originalPrice - _amount;
        if (discountedPrice < 0)
        {
            return 0;
        }
        return discountedPrice;
    }
}