using HotelBooking.Models;

namespace Block7.Operations
{
    public interface IBookingCreation
    {
        void Create(BookingRequest request);
    }

    public interface IBookingCancellation
    {
        void Cancel(Guid bookingId);
    }

    public interface IInvoicing
    {
        void GenerateInvoice(Guid bookingId);
    }

    public interface IReminders
    {
        void SendReminder(Guid bookingId);
    }
}