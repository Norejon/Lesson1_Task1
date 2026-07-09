using HotelBooking.Models;

namespace Block7.Pricing
{
    public class SuitePricing : IRoomPricingStrategy
    {
        private readonly decimal _pricePerNight;
        private readonly decimal _butlerFeePerNight;

        public SuitePricing(decimal pricePerNight, decimal butlerFeePerNight = 200m)
        {
            _pricePerNight = pricePerNight;
            _butlerFeePerNight = butlerFeePerNight;
        }

        public string StrategyName => "Suite with Butler Pricing";

        public Money CalculatePrice(BookingRequest request)
        {
            int nights = request.CheckOut.DayNumber - request.CheckIn.DayNumber;
            decimal totalPrice = nights * _pricePerNight;

            if (request is SuiteBookingRequest suiteRequest && suiteRequest.HasButlerService)
            {
                totalPrice += nights * _butlerFeePerNight;
            }

            return new Money(totalPrice, "USD");
        }
    }
}

//Де дотримано OCP: У класі BookingService. 
// Завдяки інтерфейсу IRoomPricingStrategy ми змогли додати нову логіку ціноутворення для люкс-номерів (SuitePricing),
// взагалі не змінюючи код BookingService чи існуючих стратегій.

//Де довелося б порушити OCP: У класі BookingValidator. 
// Якщо для SuiteBookingRequest з'являться специфічні правила (наприклад, "дворецького можна найняти тільки при бронюванні від 2 ночей"),
// нам доведеться лізти в існуючий клас BookingValidator і дописувати туди нові if, що порушує принцип закритості для модифікації 
// (краще було б зробити інтерфейс IBookingValidator і писати окремі валідатори для різних типів).