using TrainTicketReservationSystem.Models;

namespace TrainTicketReservationSystem.Services
{
  public interface IBookingService
  {
    List<Booking> GetAllBookings();

    Booking? GetById(int id);

    void CreateBooking(Booking booking);

    bool UpdateBooking(Booking booking);

    bool DeleteBooking(int id);
  }
}
