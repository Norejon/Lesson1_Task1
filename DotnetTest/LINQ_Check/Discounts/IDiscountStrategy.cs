public interface IDiscountStrategy
{
decimal ApplyDiscount(decimal originalPrice);
string Description { get; }
}