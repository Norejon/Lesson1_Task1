using HotelBooking.Models;

namespace Block7.Pricing
{
    public class StandardPricing : IRoomPricingStrategy
    {
        private readonly decimal _pricePerNight;

        public StandardPricing(decimal pricePerNight)
        {
            _pricePerNight = pricePerNight;
        }

        public string StrategyName => "Standard Pricing";

        public Money CalculatePrice(BookingRequest request)
        {
            int nights = request.CheckOut.DayNumber - request.CheckIn.DayNumber;
            return new Money(nights * _pricePerNight, "USD");
        }

    }
}