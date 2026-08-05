using Microsoft.AspNetCore.Mvc;
using TrainTicketReservationSystem.Models;
using TrainTicketReservationSystem.Models.Bookings;
using TrainTicketReservationSystem.Models.Journeys;
using TrainTicketReservationSystem.Services.Bookings;
using TrainTicketReservationSystem.Services.Journeys;

namespace TrainTicketReservationSystem.Controllers
{
  public sealed class BookingController : Controller
  {
    private readonly IBookingApiClient _bookingApiClient;
    private readonly IJourneyApiClient _journeyApiClient;
    private readonly ILogger<BookingController> _logger;

    public BookingController(
        IBookingApiClient bookingApiClient,
        IJourneyApiClient journeyApiClient,
        ILogger<BookingController> logger)
    {
      _bookingApiClient = bookingApiClient;
      _journeyApiClient = journeyApiClient;
      _logger = logger;
    }

    // ---------------------------------------------------------
    // BOOKING LIST
    // ---------------------------------------------------------

    [HttpGet]
    public async Task<IActionResult> Index(
    string? search,
    DateTime? date,
    string? recurring,
    CancellationToken cancellationToken)
    {
      var searchTerm = search?.Trim();

      var normalizedRecurring =
          recurring?.Trim() switch
          {
            "Recurring" => "Recurring",
            "Normal" => "Normal",
            _ => null
          };

      try
      {
        var bookings =
            await _bookingApiClient.GetAllBookings(
                cancellationToken);

        IEnumerable<BookingDto> filteredBookings =
            bookings;

        // Search across several useful booking fields.
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
          filteredBookings =
              filteredBookings.Where(booking =>
                  ContainsIgnoreCase(
                      booking.PassengerName,
                      searchTerm) ||

                  ContainsIgnoreCase(
                      booking.Route,
                      searchTerm) ||

                  ContainsIgnoreCase(
                      booking.DepartureStation,
                      searchTerm) ||

                  ContainsIgnoreCase(
                      booking.DestinationStation,
                      searchTerm) ||

                  ContainsIgnoreCase(
                      booking.SeatNumber,
                      searchTerm) ||

                  ContainsIgnoreCase(
                      booking.NIC,
                      searchTerm) ||

                  ContainsIgnoreCase(
                      booking.TelephoneNo,
                      searchTerm));
        }

        // Filter by exact journey date.
        if (date.HasValue)
        {
          filteredBookings =
              filteredBookings.Where(booking =>
                  booking.Date.Date ==
                  date.Value.Date);
        }

        // Filter by recurring or one-time bookings.
        if (normalizedRecurring == "Recurring")
        {
          filteredBookings =
              filteredBookings.Where(booking =>
                  booking.IsRecurring);
        }
        else if (normalizedRecurring == "Normal")
        {
          filteredBookings =
              filteredBookings.Where(booking =>
                  !booking.IsRecurring);
        }

        var model = new BookingFilter
        {
          Search = searchTerm,
          Date = date,
          Recurring = normalizedRecurring,

          Bookings = filteredBookings
                .OrderBy(booking => booking.Date)
                .ThenBy(booking =>
                    booking.DepartureTime)
                .ToList()
        };

        return View(model);
      }
      catch (OperationCanceledException)
          when (cancellationToken.IsCancellationRequested)
      {
        return new EmptyResult();
      }
      catch (BookingApiException exception)
      {
        _logger.LogWarning(
            exception,
            "The Booking API rejected the booking-list request.");

        ViewBag.ErrorMessage =
            exception.Errors.FirstOrDefault()
            ?? "Bookings could not be loaded.";

        return View(new BookingFilter
        {
          Search = searchTerm,
          Date = date,
          Recurring = normalizedRecurring,
          Bookings = Array.Empty<BookingDto>()
        });
      }
      catch (HttpRequestException exception)
      {
        _logger.LogError(
            exception,
            "The Booking API could not be reached while loading bookings.");

        ViewBag.ErrorMessage =
            "The Booking service is temporarily unavailable. Please try again.";

        return View(new BookingFilter
        {
          Search = searchTerm,
          Date = date,
          Recurring = normalizedRecurring,
          Bookings = Array.Empty<BookingDto>()
        });
      }
    }

    // ---------------------------------------------------------
    // CREATE BOOKING
    // ---------------------------------------------------------

    [HttpGet]
    public async Task<IActionResult> Create()
    {
      await LoadRoutesAsync();

      var model = new CreateBookingRequest
      {
        Date = DateTime.Today.AddDays(1)
      };

      return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        CreateBookingRequest request,
        CancellationToken cancellationToken)
    {
      ValidateBookingRequest(request);

      if (!ModelState.IsValid)
      {
        await LoadRoutesAsync();

        return View(request);
      }

      try
      {
        var booking =
            await _bookingApiClient.CreateBooking(
                request,
                cancellationToken);

        if (booking is null)
        {
          ModelState.AddModelError(
              string.Empty,
              "The Booking API returned an empty response.");

          await LoadRoutesAsync();

          return View(request);
        }

        TempData["SuccessMessage"] =
            "Booking created successfully.";

        return RedirectToAction(nameof(Index));
      }
      catch (BookingApiException exception)
      {
        AddApiErrorsToModelState(exception);

        await LoadRoutesAsync();

        return View(request);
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
            "The Booking API could not be reached while creating a booking.");

        ModelState.AddModelError(
            string.Empty,
            "The Booking service is temporarily unavailable. Please try again.");

        await LoadRoutesAsync();

        return View(request);
      }
    }

    // ---------------------------------------------------------
    // EDIT BOOKING
    // ---------------------------------------------------------

    [HttpGet]
    public async Task<IActionResult> Edit(
        Guid id,
        CancellationToken cancellationToken)
    {
      if (id == Guid.Empty)
      {
        TempData["ErrorMessage"] =
            "Invalid booking ID.";

        return RedirectToAction(nameof(Index));
      }

      try
      {
        var booking =
            await _bookingApiClient.GetBookingById(
                id,
                cancellationToken);

        if (booking is null)
        {
          TempData["ErrorMessage"] =
              "Booking was not found.";

          return RedirectToAction(nameof(Index));
        }

        await LoadRoutesAsync();

        var model = new CreateBookingRequest
        {
          BookingId = booking.BookingId,
          Date = booking.Date,
          DepartureTime = booking.DepartureTime,

          RouteId = booking.RouteId,
          Route = booking.Route,

          DepartureStationId =
                booking.DepartureStationId,

          DepartureStation =
                booking.DepartureStation,

          DestinationStationId =
                booking.DestinationStationId,

          DestinationStation =
                booking.DestinationStation,

          ScheduleId = booking.ScheduleId,

          ClassType = booking.ClassType,

          SeatId = booking.SeatId,
          SeatNumber = booking.SeatNumber,

          Price = booking.Price,

          IsRecurring = booking.IsRecurring,
          RecurringType = booking.RecurringType,

          PassengerName = booking.PassengerName,
          NIC = booking.NIC,
          TelephoneNo = booking.TelephoneNo,
          Address = booking.Address
        };

        return View(model);
      }
      catch (BookingApiException exception)
      {
        _logger.LogWarning(
            exception,
            "The Booking API rejected the request while loading booking {BookingId}.",
            id);

        TempData["ErrorMessage"] =
            exception.Errors.FirstOrDefault()
            ?? "The booking could not be loaded.";

        return RedirectToAction(nameof(Index));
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
            "The Booking API could not be reached while loading booking {BookingId}.",
            id);

        TempData["ErrorMessage"] =
            "The Booking service is temporarily unavailable.";

        return RedirectToAction(nameof(Index));
      }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        CreateBookingRequest request,
        CancellationToken cancellationToken)
    {
      if (request.BookingId == Guid.Empty)
      {
        TempData["ErrorMessage"] =
            "Invalid booking ID.";

        return RedirectToAction(nameof(Index));
      }

      ValidateBookingRequest(request);

      if (!ModelState.IsValid)
      {
        await LoadRoutesAsync();

        return View(request);
      }

      try
      {
        var updatedBooking =
            await _bookingApiClient.EditBooking(
                request.BookingId,
                request,
                cancellationToken);

        if (updatedBooking is null)
        {
          ModelState.AddModelError(
              string.Empty,
              "The Booking API returned an empty response.");

          await LoadRoutesAsync();

          return View(request);
        }

        TempData["SuccessMessage"] =
            "Booking updated successfully.";

        return RedirectToAction(nameof(Index));
      }
      catch (BookingApiException exception)
      {
        AddApiErrorsToModelState(exception);

        await LoadRoutesAsync();

        return View(request);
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
            "The Booking API could not be reached while updating booking {BookingId}.",
            request.BookingId);

        ModelState.AddModelError(
            string.Empty,
            "The Booking service is temporarily unavailable. Please try again.");

        await LoadRoutesAsync();

        return View(request);
      }
    }

    // ---------------------------------------------------------
    // DELETE BOOKING
    // ---------------------------------------------------------

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteBooking(
        Guid id,
        CancellationToken cancellationToken)
    {
      if (id == Guid.Empty)
      {
        TempData["ErrorMessage"] =
            "Invalid booking ID.";

        return RedirectToAction(nameof(Index));
      }

      try
      {
        await _bookingApiClient.DeleteBooking(
            id,
            cancellationToken);

        TempData["SuccessMessage"] =
            "Booking deleted successfully.";

        return RedirectToAction(nameof(Index));
      }
      catch (BookingApiException exception)
      {
        _logger.LogWarning(
            exception,
            "The Booking API rejected deletion of booking {BookingId}.",
            id);

        TempData["ErrorMessage"] =
            exception.Errors.FirstOrDefault()
            ?? "The booking could not be deleted.";

        return RedirectToAction(nameof(Index));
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
            "The Booking API could not be reached while deleting booking {BookingId}.",
            id);

        TempData["ErrorMessage"] =
            "The Booking service is temporarily unavailable.";

        return RedirectToAction(nameof(Index));
      }
    }

    // ---------------------------------------------------------
    // AJAX: ROUTE STATIONS
    // ---------------------------------------------------------

    [HttpGet]
    public async Task<IActionResult> GetStations(
        Guid routeId)
    {
      if (routeId == Guid.Empty)
      {
        return BadRequest(new
        {
          message =
                "A valid route must be selected."
        });
      }

      try
      {
        var stations =
            await _journeyApiClient.GetStations(
                routeId);

        return Json(stations);
      }
      catch (HttpRequestException exception)
      {
        _logger.LogError(
            exception,
            "The Journey API could not return stations for route {RouteId}.",
            routeId);

        return StatusCode(
            StatusCodes.Status503ServiceUnavailable,
            new
            {
              message =
                    "Stations are temporarily unavailable."
            });
      }
    }

    // ---------------------------------------------------------
    // AJAX: JOURNEY SCHEDULES
    // ---------------------------------------------------------

    [HttpGet]
    public async Task<IActionResult> GetSchedules(
        Guid routeId,
        DateTime date)
    {
      if (routeId == Guid.Empty)
      {
        return BadRequest(new
        {
          message =
                "A valid route must be selected."
        });
      }

      if (date == default)
      {
        return BadRequest(new
        {
          message =
                "A valid journey date must be selected."
        });
      }

      if (date.Date <= DateTime.Today)
      {
        return BadRequest(new
        {
          message =
                "Journey date must be in the future."
        });
      }

      try
      {
        var schedules =
            await _journeyApiClient.GetSchedules(
                routeId,
                date);

        return Json(schedules);
      }
      catch (HttpRequestException exception)
      {
        _logger.LogError(
            exception,
            "The Journey API could not return schedules for route {RouteId} and date {JourneyDate}.",
            routeId,
            date);

        return StatusCode(
            StatusCodes.Status503ServiceUnavailable,
            new
            {
              message =
                    "Schedules are temporarily unavailable."
            });
      }
    }

    // ---------------------------------------------------------
    // AJAX: AVAILABLE SEATS
    // ---------------------------------------------------------

    [HttpGet]
    public async Task<IActionResult> GetAvailableSeats(
        Guid scheduleId,
        string classType,
        CancellationToken cancellationToken)
    {
      if (scheduleId == Guid.Empty)
      {
        return BadRequest(new
        {
          message =
                "A valid schedule must be selected."
        });
      }

      if (string.IsNullOrWhiteSpace(classType))
      {
        return BadRequest(new
        {
          message =
                "A travel class must be selected."
        });
      }

      try
      {
        var seats =
            await _bookingApiClient.GetAvailableSeats(
                scheduleId,
                classType,
                cancellationToken);

        return Json(seats);
      }
      catch (BookingApiException exception)
      {
        _logger.LogWarning(
            exception,
            "The Booking API rejected the available-seat request for schedule {ScheduleId}.",
            scheduleId);

        return StatusCode(
            (int)exception.StatusCode,
            new
            {
              message =
                    exception.Errors.FirstOrDefault()
                    ?? "Available seats could not be loaded.",

              errors = exception.Errors
            });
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
            "The Booking API could not return available seats for schedule {ScheduleId}.",
            scheduleId);

        return StatusCode(
            StatusCodes.Status503ServiceUnavailable,
            new
            {
              message =
                    "Available seats are temporarily unavailable."
            });
      }
    }

    // ---------------------------------------------------------
    // PRIVATE HELPERS
    // ---------------------------------------------------------

    private void ValidateBookingRequest(
        CreateBookingRequest request)
    {
      if (request.Date == default ||
          request.Date.Date <= DateTime.Today)
      {
        ModelState.AddModelError(
            nameof(request.Date),
            "Journey date must be in the future.");
      }

      if (request.DepartureTime == default)
      {
        ModelState.AddModelError(
            nameof(request.DepartureTime),
            "Departure time is required.");
      }

      if (request.RouteId == Guid.Empty)
      {
        ModelState.AddModelError(
            nameof(request.RouteId),
            "Select a train route.");
      }

      if (request.ScheduleId == Guid.Empty)
      {
        ModelState.AddModelError(
            nameof(request.ScheduleId),
            "Select a departure schedule.");
      }

      if (request.DepartureStationId == Guid.Empty)
      {
        ModelState.AddModelError(
            nameof(request.DepartureStationId),
            "Select a departure station.");
      }

      if (request.DestinationStationId == Guid.Empty)
      {
        ModelState.AddModelError(
            nameof(request.DestinationStationId),
            "Select a destination station.");
      }

      if (request.DepartureStationId != Guid.Empty &&
          request.DepartureStationId ==
          request.DestinationStationId)
      {
        ModelState.AddModelError(
            nameof(request.DestinationStationId),
            "Departure and destination stations must be different.");
      }

      if (request.SeatId == Guid.Empty)
      {
        ModelState.AddModelError(
            nameof(request.SeatId),
            "Select an available seat.");
      }

      if (string.IsNullOrWhiteSpace(
              request.ClassType))
      {
        ModelState.AddModelError(
            nameof(request.ClassType),
            "Select a travel class.");
      }

      if (request.Price <= 0)
      {
        ModelState.AddModelError(
            nameof(request.Price),
            "Ticket price must be greater than zero.");
      }

      if (string.IsNullOrWhiteSpace(
              request.PassengerName))
      {
        ModelState.AddModelError(
            nameof(request.PassengerName),
            "Passenger name is required.");
      }

      if (string.IsNullOrWhiteSpace(request.NIC))
      {
        ModelState.AddModelError(
            nameof(request.NIC),
            "NIC is required.");
      }

      if (string.IsNullOrWhiteSpace(
              request.TelephoneNo))
      {
        ModelState.AddModelError(
            nameof(request.TelephoneNo),
            "Telephone number is required.");
      }

      if (string.IsNullOrWhiteSpace(
              request.Address))
      {
        ModelState.AddModelError(
            nameof(request.Address),
            "Address is required.");
      }

      if (request.IsRecurring &&
          string.IsNullOrWhiteSpace(
              request.RecurringType))
      {
        ModelState.AddModelError(
            nameof(request.RecurringType),
            "Select a recurring type.");
      }

      if (!request.IsRecurring)
      {
        request.RecurringType = null;
      }
    }

    private async Task LoadRoutesAsync()
    {
      try
      {
        ViewBag.Routes =
            await _journeyApiClient.GetRoutes();
      }
      catch (HttpRequestException exception)
      {
        _logger.LogError(
            exception,
            "The Journey API could not be reached while loading routes.");

        ViewBag.Routes =
            Array.Empty<RouteOptionDto>();

        ViewBag.JourneyErrorMessage =
            "Journey information is temporarily unavailable.";
      }
    }

    private void AddApiErrorsToModelState(
        BookingApiException exception)
    {
      _logger.LogWarning(
          exception,
          "The Booking API rejected a booking operation.");

      foreach (var error in exception.Errors)
      {
        ModelState.AddModelError(
            string.Empty,
            error);
      }
    }

    private static BookingFilter
        CreateEmptyBookingFilter()
    {
      return new BookingFilter
      {
        Bookings = new List<BookingDto>()
      };
    }

    private static bool ContainsIgnoreCase(
    string? source,
    string searchTerm)
    {
      return !string.IsNullOrWhiteSpace(source) &&
             source.Contains(
                 searchTerm,
                 StringComparison.OrdinalIgnoreCase);
    }
  }
}