using Microsoft.AspNetCore.Mvc;
using TrainTicketReservationSystem.Models;
using TrainTicketReservationSystem.Models.Bookings;
using TrainTicketReservationSystem.Services.Bookings;

namespace TrainTicketReservationSystem.Controllers
{
  public class ChartController : Controller
  {
    private readonly IBookingApiClient
        _bookingApiClient;

    private readonly ILogger<ChartController>
        _logger;

    public ChartController(
        IBookingApiClient bookingApiClient,
        ILogger<ChartController> logger)
    {
      _bookingApiClient = bookingApiClient;
      _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        DateTime? fromDate,
        DateTime? toDate,
        CancellationToken cancellationToken)
    {
      if (fromDate.HasValue &&
          toDate.HasValue &&
          fromDate.Value.Date >
          toDate.Value.Date)
      {
        ViewBag.ErrorMessage =
            "The From Date cannot be later than the To Date.";

        return View(CreateEmptyReport());
      }

      IReadOnlyList<BookingDto> bookings;

      try
      {
        bookings =
            await _bookingApiClient
                .GetAllBookings(
                    cancellationToken);
      }
      catch (OperationCanceledException)
          when (cancellationToken
              .IsCancellationRequested)
      {
        return new EmptyResult();
      }
      catch (HttpRequestException exception)
      {
        _logger.LogError(
            exception,
            "The Booking API could not be reached while generating the booking report.");

        ViewBag.ErrorMessage =
            "Booking information is temporarily unavailable. Please try again.";

        return View(CreateEmptyReport());
      }

      var filteredBookings =
          bookings.AsEnumerable();

      if (fromDate.HasValue)
      {
        filteredBookings =
            filteredBookings.Where(
                booking =>
                    booking.Date.Date >=
                    fromDate.Value.Date);
      }

      if (toDate.HasValue)
      {
        filteredBookings =
            filteredBookings.Where(
                booking =>
                    booking.Date.Date <=
                    toDate.Value.Date);
      }

      var bookingList =
          filteredBookings.ToList();

      var routeGroups =
          bookingList
              .GroupBy(
                  booking =>
                      $"{booking.DepartureStation} → " +
                      $"{booking.DestinationStation}")
              .OrderBy(group => group.Key)
              .ToList();

      var report = new Report
      {
        TotalBookings =
              bookingList.Count,

        RecurringBookings =
              bookingList.Count(
                  booking =>
                      booking.IsRecurring),

        NormalBookings =
              bookingList.Count(
                  booking =>
                      !booking.IsRecurring),

        TotalRevenue =
              bookingList.Sum(
                  booking =>
                      booking.Price),

        RouteLabels =
              routeGroups
                  .Select(group => group.Key)
                  .ToList(),

        RouteCounts =
              routeGroups
                  .Select(group => group.Count())
                  .ToList(),

        RouteReports =
              routeGroups
                  .Select(group =>
                      new RouteReport
                      {
                        Route = group.Key,

                        BookingCount =
                              group.Count(),

                        Revenue =
                              group.Sum(
                                  booking =>
                                      booking.Price)
                      })
                  .ToList()
      };

      return View(report);
    }

    private static Report CreateEmptyReport()
    {
      return new Report
      {
        TotalBookings = 0,
        RecurringBookings = 0,
        NormalBookings = 0,
        TotalRevenue = 0,
        RouteLabels = new List<string>(),
        RouteCounts = new List<int>(),
        RouteReports =
              new List<RouteReport>()
      };
    }
  }
}