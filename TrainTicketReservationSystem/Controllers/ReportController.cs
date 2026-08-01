using Microsoft.AspNetCore.Mvc;
using TrainTicketReservationSystem.Services;
using TrainTicketReservationSystem.Models;

namespace TrainTicketReservationSystem.Controllers
{
  public class ReportController : Controller
  {
    private readonly IBookingService _bookingService;
    public ReportController(IBookingService bookingService)
    {
      _bookingService = bookingService;
    }
    public IActionResult Index(DateTime? fromDate, DateTime? toDate)
    {
      var bookings = _bookingService.GetAllBookings();

      if (fromDate.HasValue)
      {
        bookings = bookings
            .Where(x => x.Date >= fromDate.Value.Date)
            .ToList();
      }


      if (toDate.HasValue)
      {
        bookings = bookings
            .Where(x => x.Date <= toDate.Value.Date)
            .ToList();
      }

      var report = new Report
      {
        TotalBookings = bookings.Count,

        RecurringBookings = bookings.Count(x => x.IsRecurring),

        NormalBookings = bookings.Count(x => !x.IsRecurring),

        TotalRevenue = bookings.Sum(x => x.Price),
        RouteLabels = bookings
          .GroupBy(x => $"{x.DepartureStation} → {x.DestinationStation}")
          .Select(x => x.Key)
          .ToList(),
        RouteCounts = bookings
          .GroupBy(x => $"{x.DepartureStation} → {x.DestinationStation}")
          .Select(x => x.Count())
          .ToList(),
      };


      return View(report);
    }
  }
}
