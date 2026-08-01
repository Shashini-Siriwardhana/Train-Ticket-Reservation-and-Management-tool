using Bookings.Application.Abstractions;
using TrainTicketReservationSystem.Models;

namespace TrainTicketReservationSystem.Services
{
  public sealed class BookingService : IBookingService
  {
    private readonly List<Booking> bookings = new();


    public List<Booking> GetAllBookings()
    {
      return bookings;
    }


    public void CreateBooking(Booking booking)
    {
      booking.BookingId = bookings.Any()
        ? bookings.Max(x => x.BookingId) + 1
        : 1;

      bookings.Add(booking);
    }


    public Booking GetById(int id)
    {
      return bookings.FirstOrDefault(x => x.BookingId == id);
    }


    public bool UpdateBooking(Booking booking)
    {
      var existingBooking =
          GetById(booking.BookingId);
      if (existingBooking == null)
      {
        return false;
      }
      existingBooking.Date = booking.Date;
      existingBooking.DepartureTime = booking.DepartureTime;
      existingBooking.Route = booking.Route;
      existingBooking.DepartureStation = booking.DepartureStation;
      existingBooking.DestinationStation = booking.DestinationStation;
      existingBooking.SeatNumber = booking.SeatNumber;
      existingBooking.Price = booking.Price;
      existingBooking.SpecialRequest = booking.SpecialRequest;
      existingBooking.IsRecurring = booking.IsRecurring;
      existingBooking.RecurringType = booking.RecurringType;
      existingBooking.PassengerName = booking.PassengerName;
      existingBooking.NIC = booking.NIC;
      existingBooking.TelephoneNo = booking.TelephoneNo;
      existingBooking.Address = booking.Address;
      return true;

    }


    public bool DeleteBooking(int id)
    {
      var booking = GetById(id);

      if (booking == null)
      {
        return false;
      }
      bookings.Remove(booking);

      return true;
    }
  }
}
