
using HotelBooking.Models;
namespace Block7.Pricing
{
    public interface IRoomPricingStrategy
    {
        Money CalculatePrice(BookingRequest request);
        string StrategyName { get; }
    }
}