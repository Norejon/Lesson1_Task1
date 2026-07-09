using Block7.Notifications;
using Block7.Pricing;
using HotelBooking.Models;

namespace Block7.Services
{
    public class BookingService
    {
        private readonly BookingValidator _validator;
        private readonly IRoomPricingStrategy _pricingStrategy;
        private readonly BookingRepository _repository;
        private readonly INotificationChannel _notificationChannel;

        // Передаємо всі залежності через конструктор
        public BookingService(
            BookingValidator validator,
            IRoomPricingStrategy pricingStrategy,
            BookingRepository repository,
            INotificationChannel notificationChannel)
        {
            _validator = validator;
            _pricingStrategy = pricingStrategy;
            _repository = repository;
            _notificationChannel = notificationChannel;
        }

        public void CreateBooking(BookingRequest request)
        {
            _validator.Validate(request);

            Money price = _pricingStrategy.CalculatePrice(request);

            var booking = new Booking
            {
                Id = Guid.NewGuid(),
                Request = request
            };

            _repository.Save(booking);

            _notificationChannel.Send($"Your booking is confirmed! Total price: {price.Amount} {price.Currency}");
        }
    }
}