using TrainTicketReservationSystem.Models;

namespace Bookings.Application.Abstractions;
  public interface IBookingService
  {
    List<Booking> GetAllBookings();

    Booking? GetById(int id);

    void CreateBooking(Booking booking);

    bool UpdateBooking(Booking booking);

    bool DeleteBooking(int id);
  }