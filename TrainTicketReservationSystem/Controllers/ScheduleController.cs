using Microsoft.AspNetCore.Mvc;
using TrainTicketReservationSystem.Models;
using TrainTicketReservationSystem.Models.Bookings;
using TrainTicketReservationSystem.Services.Bookings;

namespace TrainTicketReservationSystem.Controllers
{
  public class ScheduleController : Controller
  {
    private const int RecurringOccurrenceCount = 10;

    private readonly IBookingApiClient _bookingApiClient;
    private readonly ILogger<ScheduleController> _logger;

    public ScheduleController(
        IBookingApiClient bookingApiClient,
        ILogger<ScheduleController> logger)
    {
      _bookingApiClient = bookingApiClient;
      _logger = logger;
    }

    [HttpGet]
    public IActionResult Create()
    {
      return View();
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        CancellationToken cancellationToken)
    {
      IReadOnlyList<BookingDto> bookings;

      try
      {
        bookings =
            await _bookingApiClient.GetAllBookings(
                cancellationToken);
      }
      catch (OperationCanceledException)
          when (cancellationToken.IsCancellationRequested)
      {
        return new EmptyResult();
      }
      catch (HttpRequestException exception)
      {
        _logger.LogError(
            exception,
            "The Booking API could not be reached while loading the calendar.");

        ViewBag.ErrorMessage =
            "Booking calendar information is temporarily unavailable.";

        return View(new List<Schedule>());
      }

      var calendarEvents =
          CreateCalendarEvents(bookings);

      return View(calendarEvents);
    }

    private List<Schedule> CreateCalendarEvents(
        IEnumerable<BookingDto> bookings)
    {
      var calendarEvents =
          new List<Schedule>();

      foreach (var booking in bookings)
      {
        if (!booking.IsRecurring)
        {
          calendarEvents.Add(
              CreateCalendarEvent(
                  booking,
                  booking.Date,
                  "blue"));

          continue;
        }

        AddRecurringEvents(
            booking,
            calendarEvents);
      }

      return calendarEvents;
    }

    private void AddRecurringEvents(
        BookingDto booking,
        ICollection<Schedule> calendarEvents)
    {
      var occurrenceDate =
          booking.Date.Date;

      for (var occurrence = 0;
           occurrence < RecurringOccurrenceCount;
           occurrence++)
      {
        calendarEvents.Add(
            CreateCalendarEvent(
                booking,
                occurrenceDate,
                "green"));

        var nextDate =
            GetNextOccurrenceDate(
                occurrenceDate,
                booking.RecurringType);

        if (!nextDate.HasValue)
        {
          _logger.LogWarning(
              "Booking {BookingId} has an unsupported recurring type: {RecurringType}.",
              booking.BookingId,
              booking.RecurringType);

          break;
        }

        occurrenceDate =
            nextDate.Value;
      }
    }

    private static Schedule CreateCalendarEvent(
        BookingDto booking,
        DateTime occurrenceDate,
        string color)
    {
      var startDateTime =
          occurrenceDate.Date.Add(
              booking.DepartureTime.TimeOfDay);

      var recurringText =
          booking.IsRecurring
              ? $" ({booking.RecurringType})"
              : string.Empty;

      return new Schedule
      {
        Title =
              $"{booking.DepartureStation} → " +
              $"{booking.DestinationStation}" +
              recurringText,

        Start =
              startDateTime.ToString(
                  "yyyy-MM-ddTHH:mm:ss"),

        Color = color
      };
    }

    private static DateTime? GetNextOccurrenceDate(
        DateTime currentDate,
        string? recurringType)
    {
      return recurringType switch
      {
        "Daily" =>
            currentDate.AddDays(1),

        "Weekly" =>
            currentDate.AddDays(7),

        "Monthly" =>
            currentDate.AddMonths(1),

        _ => null
      };
    }
  }
}