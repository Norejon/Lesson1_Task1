
using Block7.Pricing;
using HotelBooking.Models;

namespace Block7
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("=== Система бронювання готелю ===");

        }

        public static Money CalculateBookingPrice(BookingRequest request, IRoomPricingStrategy pricingStrategy)
        {
            return pricingStrategy.CalculatePrice(request);
        }
    }
}