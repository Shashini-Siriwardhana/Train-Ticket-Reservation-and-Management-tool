using Microsoft.AspNetCore.Mvc;
using TrainTicketReservationSystem.Models;
using TrainTicketReservationSystem.Models.Bookings;
using TrainTicketReservationSystem.Services;
using TrainTicketReservationSystem.Services.Bookings;

namespace TrainTicketReservationSystem.Controllers
{
  public class BookingController : Controller
  {
    private readonly IBookingApiClient _bookingApiClient;

    public BookingController(IBookingApiClient bookingApiClient)
    {
      _bookingApiClient = bookingApiClient;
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
    public IActionResult Create()
    {
      ViewBag.Routes = new List<string>
      {
          "Colombo - Galle",
          "Colombo - Kandy",
          "Matara - Colombo"
      };
      var model = new CreateBookingRequest 
      { 
      };
      return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateBookingRequest request)
    {
      var booking = await _bookingApiClient.CreateBooking(request);

      if (booking.Date.Date <= DateTime.Today)
      {
        ModelState.AddModelError(
            "Date",
            "Journey date cannot be in the past"
        );
      }

      if (booking is null)
      {
        ModelState.AddModelError(
            string.Empty,
            "The booking could not be created.");

        return View(request);
      }

      TempData["SuccessMessage"] =
                "Booking created successfully.";
      return RedirectToAction(nameof(Index));
      
    }
  }
}