using Block7.Pricing;
using HotelBooking.Models;

public class WeekendSurchargePricing : IRoomPricingStrategy
{
    private readonly decimal _pricePerNight;

    public WeekendSurchargePricing(decimal pricePerNight)
    {
        _pricePerNight = pricePerNight;
    }

    public string StrategyName => "Weekend Surcharge Pricing";

    public Money CalculatePrice(BookingRequest request)
    {
        int nights = request.CheckOut.DayNumber - request.CheckIn.DayNumber;
        decimal basePrice = nights * _pricePerNight;

        if (request.CheckIn.DayOfWeek == DayOfWeek.Friday || request.CheckIn.DayOfWeek == DayOfWeek.Saturday)
        {
            basePrice *= 1.20m;
        }

        return new Money(basePrice, "USD");
    }

}