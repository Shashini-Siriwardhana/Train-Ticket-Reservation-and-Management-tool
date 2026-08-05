using Microsoft.AspNetCore.Mvc;
using TrainTicketReservationSystem.Models;
using TrainTicketReservationSystem.Services;
using TrainTicketReservationSystem.Services.Bookings;

namespace TrainTicketReservationSystem.Controllers
{
  public class BookingControllerOld : Controller
  {
    private readonly BookingService _service;
    private readonly IBookingApiClient _bookingApiClient;

    private readonly List<TrainRoute> routes = new()
    {
        new TrainRoute
        {
            Name = "Matara → Colombo",
            Stations = new List<string>
            {
                "Matara",
                "Weligama",
                "Galle",
                "Hikkaduwa",
                "Kalutara",
                "Colombo"
            }
        },
        new TrainRoute
        {
            Name = "Colombo → Matara",
            Stations = new List<string>
            {
                "Colombo",
                "Kalutara",
                "Hikkaduwa",
                "Galle",
                "Weligama",
                "Matara"
            }
        },
        new TrainRoute
        {
            Name = "Colombo → Kandy",
            Stations = new List<string>
            {
                "Colombo",
                "Ragama",
                "Gampaha",
                "Peradeniya",
                "Kandy"
            }
        },
        new TrainRoute
        {
            Name = "Kandy → Colombo",
            Stations = new List<string>
            {
                "Kandy",
                "Peradeniya",
                "Gampaha",
                "Ragama",
                "Colombo"
            }
        }
    };
    public BookingControllerOld(BookingService service)
    {
      _service = service;
    }

    public IActionResult Index(
      string? search,
      DateTime? date,
      string? recurring)
      {
        var bookings = _service.GetAllBookings();
        if (!string.IsNullOrEmpty(search))
        {
          bookings = bookings
              .Where(x =>
                  x.DepartureStation?.Contains(search, StringComparison.OrdinalIgnoreCase) == true ||
                  x.DestinationStation?.Contains(search, StringComparison.OrdinalIgnoreCase) == true ||
                  x.SeatNumber?.Contains(search, StringComparison.OrdinalIgnoreCase) == true
              )
              .ToList();
        }
        if (date.HasValue)
        {
          bookings = bookings
              .Where(x => x.Date.Date == date.Value.Date)
              .ToList();
        }
        if (!string.IsNullOrEmpty(recurring))
        {
          if (recurring == "Recurring")
          {
            bookings = bookings
                .Where(x => x.IsRecurring)
                .ToList();
          }
          else if (recurring == "Normal")
          {
            bookings = bookings
                .Where(x => !x.IsRecurring)
                .ToList();
          }
        }
        var model = new Models.Bookings.BookingFilter
        {
//           Bookings = bookings,
          Search = search,
          Date = date,
          Recurring = recurring
        };
        return View(model);
    }

    public IActionResult Create()
    {
      ViewBag.Routes = routes;
      return View();
    }

    [HttpPost]
    public IActionResult Create(Booking booking)
    {
      if (booking.Date.Date <= DateTime.Today)
      {
        ModelState.AddModelError(
            "Date",
            "Journey date cannot be in the past"
        );
      }

      if (!ModelState.IsValid)
      {
        ViewBag.Routes = routes;
        return View(booking);
      }
      _service.CreateBooking(booking);

      return RedirectToAction("Index");
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
      var booking = _service.GetById(id);

      if (!_service.UpdateBooking(booking))
      {
        return NotFound();
      }
      return View(booking);
    }

    [HttpPost]
    public IActionResult Edit(int id, Booking booking)
    {
      booking.BookingId = id;
      _service.UpdateBooking(booking);

      return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult Delete(int id)
    {
      var deleted = _service.DeleteBooking(id);
      if (!deleted)
      {
        return NotFound();
      }

      return RedirectToAction("Index");
    }

    [HttpGet]
    public IActionResult GetAvailableSeats(
      DateTime date,
      string departureStation,
      string destinationStation,
      DateTime departureTime,
      string classType)
      {
        var allSeats = new List<string>();
        switch (classType)
        {
          case "First Class":
            allSeats = new List<string>
              {
                  "FC1","FC2","FC3","FC4",
                  "FC5","FC6"
              };
            break;
          case "Second Class":
            allSeats = new List<string>
              {
                  "SC1","SC2","SC3","SC4",
                  "SC5","SC6",
                  "SC7","SC8"
              };
            break;
          case "Third Class":
            allSeats = new List<string>
              {
                  "TC1","TC2","TC3","TC4",
                  "TC5","TC6",
                  "TC7","TC8",
                  "TC9","TC10"
              };
            break;
        }
        var bookings = _service.GetAllBookings();
        var bookedSeats = bookings
            .Where(x =>
                x.Date.Date == date.Date &&
                x.DepartureStation == departureStation &&
                x.DestinationStation == destinationStation &&
                x.DepartureTime.TimeOfDay == departureTime.TimeOfDay &&
                x.ClassType == classType
            )
            .Select(x => x.SeatNumber)
            .ToList();
        var availableSeats = allSeats
            .Where(x => !bookedSeats.Contains(x))
            .ToList();
        return Json(availableSeats);
    }
  }
}