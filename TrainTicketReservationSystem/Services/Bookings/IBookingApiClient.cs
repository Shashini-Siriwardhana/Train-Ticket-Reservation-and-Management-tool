using TrainTicketReservationSystem.Models.Bookings;
using TrainTicketReservationSystem.Models.Journeys;

namespace TrainTicketReservationSystem.Services.Bookings
{
  public interface IBookingApiClient
  {
    Task<IReadOnlyList<BookingDto>> GetAllBookings(
    CancellationToken cancellationToken = default);

    Task<BookingDto?> GetBookingById(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<BookingDto?> CreateBooking(
        CreateBookingRequest request,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteBooking(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<BookingDto?> EditBooking(
        Guid id,
        CreateBookingRequest request,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<SeatOptionDto>> GetAvailableSeats(
        Guid scheduleId,
        string classType,
        CancellationToken cancellationToken = default);
  }
}