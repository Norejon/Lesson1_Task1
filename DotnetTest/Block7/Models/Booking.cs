namespace HotelBooking.Models
{
    public class Booking
    {
        public Guid Id { get; init; }
        public required BookingRequest Request { get; init; }
        public BookingStatus Status { get; private set; } = BookingStatus.Pending;

        public void Confirm() => Status = BookingStatus.Confirmed;
        public void Cancel() => Status = BookingStatus.Cancelled;
    }

    public enum BookingStatus { Pending, Confirmed, Cancelled }
}