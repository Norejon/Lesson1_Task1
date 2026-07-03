public class ExpressShipping : IShippingMethod
{
    public decimal Cost => 15m;
    public int EstimatedDays => 1;
    public string Name => "Express Shipping";

}