public class FreeShipping : IShippingMethod
{
    public decimal Cost => 0m;
    public int EstimatedDays => 7;
    public string Name => "Free Shipping";
}