public class StandardShipping : IShippingMethod
{
    public decimal Cost => 5m;
    public int EstimatedDays => 5;
    public string Name => "Standard Shipping";
}