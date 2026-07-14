using HotelBooking.Models;

namespace Block7.Services
{
    public class BookingValidator
    {
        public void Validate(BookingRequest request)
        {
            if (request.CheckOut <= request.CheckIn)
                throw new ArgumentException("Invalid dates: CheckOut має бути пізніше за CheckIn.");

            if (request.GuestsCount <= 0)
                throw new ArgumentException("Guests count має бути більшою за 0.");
        }
    }
}