public sealed class PercentageDiscount : IDiscountStrategy
{
    private readonly decimal _percent;

    public PercentageDiscount(decimal percent)
    {
        if (percent < 0 || percent > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(percent), "Відсоток має бути від 0 до 100");
        }
        _percent = percent;
    }
    public string Description => $"{_percent}% off";

    public decimal ApplyDiscount(decimal originalPrice)
    {
        return originalPrice - (originalPrice * _percent / 100);
    }

}