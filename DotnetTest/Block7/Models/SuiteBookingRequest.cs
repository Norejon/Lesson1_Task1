namespace HotelBooking.Models
{
    public record SuiteBookingRequest : BookingRequest
    {
        public bool HasButlerService { get; init; }

        public SuiteBookingRequest(Guid roomId, DateOnly checkIn, DateOnly checkOut, int guestsCount, bool hasButlerService)
            : base(roomId, checkIn, checkOut, guestsCount)
        {
            HasButlerService = hasButlerService;
        }
    }
}