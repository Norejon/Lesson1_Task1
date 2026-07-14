using HotelBooking.Models;

namespace Block7.Operations
{

    public class SimpleBookingBot : IBookingCreation, IBookingCancellation
    {
        public void Create(BookingRequest request)
        {
            Console.WriteLine($"[Bot] Creating booking for Room {request.RoomId}...");
        }

        public void Cancel(Guid bookingId)
        {
            Console.WriteLine($"[Bot] Cancelling booking {bookingId}...");
        }
    }
}