using HotelBooking.Models;
namespace Block7.Pricing
{
    public class LongStayDiscountPricing : IRoomPricingStrategy
    {
        private readonly decimal _pricePerNight;

        public LongStayDiscountPricing(decimal pricePerNight)
        {
            _pricePerNight = pricePerNight;
        }

        public string StrategyName => "Long Stay Discount Pricing";

        public Money CalculatePrice(BookingRequest request)
        {
            int nights = request.CheckOut.DayNumber - request.CheckIn.DayNumber;
            decimal basePrice = nights * _pricePerNight;

            if (nights >= 7)
            {
                basePrice *= 0.90m;
            }

            return new Money(basePrice, "USD");
        }

    }
}