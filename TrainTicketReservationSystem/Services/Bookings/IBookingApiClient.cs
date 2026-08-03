using TrainTicketReservationSystem.Models.Bookings;

namespace TrainTicketReservationSystem.Services.Bookings
{
  public interface IBookingApiClient
  {
    Task<IReadOnlyList<BookingDto>> GetAllBookings();
    Task<BookingDto?> GetBookingById(Guid id);
    Task<BookingDto?> CreateBooking(CreateBookingRequest request);
  }
}
