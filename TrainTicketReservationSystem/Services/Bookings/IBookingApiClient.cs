using TrainTicketReservationSystem.Models.Bookings;
using TrainTicketReservationSystem.Models.Journeys;

namespace TrainTicketReservationSystem.Services.Bookings
{
  public interface IBookingApiClient
  {
    Task<IReadOnlyList<BookingDto>> GetAllBookings();
    Task<BookingDto?> GetBookingById(Guid id);
    Task<BookingDto?> CreateBooking(CreateBookingRequest request);
    Task<bool> DeleteBooking(Guid id);
    Task<BookingDto?> EditBooking(Guid id, CreateBookingRequest request);
    Task<IReadOnlyList<SeatOptionDto>>GetAvailableSeats(Guid scheduleId, string classType);
  }
}
