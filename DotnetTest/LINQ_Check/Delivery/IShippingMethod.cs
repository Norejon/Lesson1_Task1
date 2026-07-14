public interface IShippingMethod
{
    decimal Cost { get; }
    int EstimatedDays { get; }
    string Name { get; }
}