using HotelBooking.Models;

namespace Block7.Services
{
    public class BookingRepository
    {
        private readonly List<Booking> _bookings = new();

        public void Save(Booking booking)
        {
            _bookings.Add(booking);
            Console.WriteLine($"[Database] Saved booking for room {booking.Request.RoomId}. Total bookings in DB: {_bookings.Count}");
        }
    }
}