using Azure.Core;
using Microsoft.AspNetCore.Mvc;
using TrainTicketReservationSystem.Models;
using TrainTicketReservationSystem.Models.Bookings;
using TrainTicketReservationSystem.Services;
using TrainTicketReservationSystem.Services.Bookings;
using TrainTicketReservationSystem.Services.Journeys;

namespace TrainTicketReservationSystem.Controllers
{
  public class BookingController : Controller
  {
    private readonly IBookingApiClient _bookingApiClient;
    private readonly IJourneyApiClient _journeyApiClient;

    public BookingController(IBookingApiClient bookingApiClient, IJourneyApiClient journeyApiClient)
    {
      _bookingApiClient = bookingApiClient;
      _journeyApiClient = journeyApiClient;
    }

    public async Task<IActionResult> Index()
    {
      var bookings = await _bookingApiClient.GetAllBookings();
      var model = new BookingFilter
      {
        Bookings = bookings ?? new List<BookingDto>(),
      };
      return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
      var routes = await _journeyApiClient.GetRoutes();
      ViewBag.Routes = routes;
      var model = new CreateBookingRequest 
      {
        Date = DateTime.Today.AddDays(1)
      };
      return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateBookingRequest request)
    {
      var booking = await _bookingApiClient.CreateBooking(request);

      if (booking.Date.Date <= DateTime.Today)
      {
        ModelState.AddModelError("Date","Journey date cannot be in the past");
      }

      if (booking is null)
      {
        ModelState.AddModelError(string.Empty, "The booking could not be created.");

        return View(request);
      }

      TempData["SuccessMessage"] = "Booking created successfully.";
      return RedirectToAction(nameof(Index));
      
    }

    [HttpGet]
    public async Task<IActionResult> GetStations(Guid routeId)
    {
      if (routeId == Guid.Empty)
      {
        return BadRequest("A valid route must be selected.");
      }

      var stations = await _journeyApiClient.GetStations(routeId);

      return Json(stations);
    }

    [HttpGet]
    public async Task<IActionResult> GetSchedules(Guid routeId, DateTime date)
    {
      if (routeId == Guid.Empty)
      {
        return BadRequest("A valid route must be selected.");
      }

      if (date == default)
      {
        return BadRequest("A valid journey date must be selected.");
      }

      var schedules =
          await _journeyApiClient.GetSchedules(routeId, date);

      return Json(schedules);
    }

    [HttpGet]
    public async Task<IActionResult> GetAvailableSeats(Guid scheduleId, string classType)
    {
      if (scheduleId == Guid.Empty)
      {
        return BadRequest("A valid schedule must be selected.");
      }

      if (string.IsNullOrWhiteSpace(classType))
      {
        return BadRequest("A class must be selected.");
      }

      var seats = await _bookingApiClient.GetAvailableSeats(scheduleId, classType);
      return Json(seats);
    }

    [HttpPost]
    public async Task<IActionResult> DeleteBooking(Guid id)
    {
      if (id == Guid.Empty)
      {
        TempData["ErrorMessage"] = "Invalid booking ID.";
        return RedirectToAction(nameof(Index));
      }

      try
      {
        var deleted = await _bookingApiClient.DeleteBooking(id);
        if (!deleted)
        {
          TempData["ErrorMessage"] = "The booking could not be deleted.";
          return RedirectToAction(nameof(Index));
        }

        TempData["SuccessMessage"] = "Booking deleted successfully.";
        return RedirectToAction(nameof(Index));
      }
      catch (HttpRequestException exception)
      {
        TempData["ErrorMessage"] = "Unable to connect to the Booking microservice.";
        return RedirectToAction(nameof(Index));
      }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id)
    {
      Console.WriteLine("here");
      Console.WriteLine(id);
      if (id == Guid.Empty)
      {
        TempData["ErrorMessage"] = "Invalid booking ID.";
        return RedirectToAction(nameof(Index));
      }

      var booking = await _bookingApiClient.GetBookingById(id);
      if (booking is null)
      {
        TempData["ErrorMessage"] = "Booking was not found.";
        return RedirectToAction(nameof(Index));
      }

      var model = new CreateBookingRequest
      {
        BookingId = booking.BookingId,
        Date = booking.Date,
        DepartureTime = booking.DepartureTime,
        RouteId = booking.RouteId,
        Route = booking.Route,
        DepartureStationId = booking.DepartureStationId,
        DepartureStation = booking.DepartureStation,
        DestinationStationId = booking.DestinationStationId,
        DestinationStation = booking.DestinationStation,
        ScheduleId = booking.ScheduleId,
        ClassType = booking.ClassType,
        SeatId = booking.SeatId,
        SeatNumber = booking.SeatNumber,
        Price = booking.Price,
        SpecialRequest = booking.SpecialRequest,
        IsRecurring = booking.IsRecurring,
        RecurringType = booking.RecurringType,
        PassengerName = booking.PassengerName,
        NIC = booking.NIC,
        TelephoneNo = booking.TelephoneNo,
        Address = booking.Address
      };

      return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(CreateBookingRequest request)
    {
      Console.WriteLine(request.BookingId);
      if (request.BookingId == Guid.Empty)
      {
        TempData["ErrorMessage"] = "Invalid booking ID.";
        return RedirectToAction(nameof(Index));
      }

      if (!ModelState.IsValid)
      {
        return View(request);
      }

      try
      {
        var response = await _bookingApiClient.EditBooking(request.BookingId, request);
        if (response is null)
        {
          ModelState.AddModelError(string.Empty, "The booking could not be updated.");

          return View(request);
        }

        TempData["SuccessMessage"] = "Booking Updated successfully.";
        return RedirectToAction(nameof(Index));
      }
      catch (HttpRequestException exception)
      {
        Console.WriteLine($"Error: {exception.Message}");
        TempData["ErrorMessage"] = "Unable to connect to the Booking microservice.";
        return View(request);
      }
    }
  }
}