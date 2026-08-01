using Microsoft.AspNetCore.Mvc;
using TrainTicketReservationSystem.Models;
using TrainTicketReservationSystem.Services;

namespace TrainTicketReservationSystem.Controllers
{
  public class ScheduleController : Controller
  {
    private readonly IBookingService _bookingService;

    public ScheduleController(IBookingService bookingService)
    {
      _bookingService = bookingService;
    }

    public IActionResult Create()
    {
      return View();
    }

    public IActionResult Index()
    {
      var bookings = _bookingService.GetAllBookings();

      var calendarEvents = new List<Schedule>();

      foreach (var booking in bookings)
      {
        if (!booking.IsRecurring)
        {
          calendarEvents.Add(new Schedule
          {
            Title = $"{booking.DepartureStation} → {booking.DestinationStation}",
            Start = booking.Date.Add(booking.DepartureTime.TimeOfDay).ToString("yyyy-MM-ddTHH:mm:ss"),
            Color = "blue"
          });
        }
        else
        {
          var date = booking.Date;

          for (int i = 0; i < 10; i++)
          {
            calendarEvents.Add(new Schedule
            {
              Title = $"{booking.DepartureStation} → {booking.DestinationStation} ({booking.RecurringType})",
              Start = date.Add(booking.DepartureTime.TimeOfDay).ToString("yyyy-MM-ddTHH:mm:ss"),
              Color = "green"
            });


            if (booking.RecurringType == "Daily")
            {
              date = date.AddDays(1);
            }
            else if (booking.RecurringType == "Weekly")
            {
              date = date.AddDays(7);
            }
            else if (booking.RecurringType == "Monthly")
            {
              date = date.AddMonths(1);
            }
          }
        }
      }

      return View(calendarEvents);
    }
  }
}