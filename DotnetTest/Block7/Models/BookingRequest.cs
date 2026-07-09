
namespace HotelBooking.Models
{
    public record BookingRequest
    {
        public Guid RoomId { get; init; }
        public DateOnly CheckIn { get; init; }
        public DateOnly CheckOut { get; init; }
        public int GuestsCount { get; init; }

        // Додаємо валідацію (перевірку) безпосередньо в конструктор
        public BookingRequest(Guid roomId, DateOnly checkIn, DateOnly checkOut, int guestsCount)
        {
            if (checkOut <= checkIn)
                throw new ArgumentException("CheckOut має бути пізніше за CheckIn.");

            if (guestsCount <= 0)
                throw new ArgumentException("Кількість гостей має бути більшою за 0.");

            RoomId = roomId;
            CheckIn = checkIn;
            CheckOut = checkOut;
            GuestsCount = guestsCount;
        }
    }
}