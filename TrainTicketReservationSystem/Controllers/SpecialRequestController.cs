using Microsoft.AspNetCore.Mvc;
using TrainTicketReservationSystem.Models.SpecialRequests;
using TrainTicketReservationSystem.Services.SpecialRequests;

namespace TrainTicketReservationSystem.Controllers
{
  public class SpecialRequestController : Controller
  {
    private readonly ISpecialRequestApiClient _specialRequestApiClient;

    public SpecialRequestController(ISpecialRequestApiClient specialRequestApiClient)
    {
      _specialRequestApiClient = specialRequestApiClient;
    }

    // GET: /SpecialRequest
    // GET: /SpecialRequest?bookingId=<guid>
    [HttpGet]
    public async Task<IActionResult> Index(Guid? bookingId, CancellationToken cancellationToken)
    {
      try
      {
        IReadOnlyList<SpecialRequestDto> requests;

        if (bookingId.HasValue && bookingId.Value != Guid.Empty)
        {
          requests = await _specialRequestApiClient.GetRequestByBookingId(bookingId.Value, cancellationToken);
          ViewBag.BookingId = bookingId.Value;
        }
        else
        {
          requests = await _specialRequestApiClient.GetAllRequests(cancellationToken);
        }

        return View(requests);
      }
      catch (HttpRequestException exception)
      {
        Console.WriteLine(exception.Message);
        ViewBag.ErrorMessage = "Unable to connect to the Booking microservice.";

        return View(Array.Empty<SpecialRequestDto>());
      }
    }

    // GET: /SpecialRequest/Create
    // GET: /SpecialRequest/Create?bookingId=<guid>
    [HttpGet]
    public IActionResult Create(Guid? bookingId)
    {
      Console.WriteLine(bookingId);
      var model = new CreateSpecialRequestRequest();

      if (bookingId.HasValue && bookingId.Value != Guid.Empty)
      {
        model.BookingId = bookingId.Value;
      }

      return View(model);
    }

    // POST: /SpecialRequest/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateSpecialRequestRequest request, CancellationToken cancellationToken)
    {
      if (!ModelState.IsValid)
      {
        return View(request);
      }

      try
      {
        var createdRequest = await _specialRequestApiClient.CreateRequest(request, cancellationToken);

        if (createdRequest is null)
        {
          ModelState.AddModelError(nameof(request.BookingId), "The selected booking does not exist.");

          return View(request);
        }

        TempData["SuccessMessage"] = "Special request created successfully.";

        return RedirectToAction(nameof(Index), new { bookingId = createdRequest.BookingId });
      }
      catch (HttpRequestException exception)
      {
        Console.WriteLine(exception.Message);
        ModelState.AddModelError(string.Empty, "Unable to connect to the Booking microservice.");

        return View(request);
      }
    }

    // GET: /SpecialRequest/Edit/{id}
    [HttpGet]
    public async Task<IActionResult> Edit(Guid id, CancellationToken cancellationToken)
    {
      if (id == Guid.Empty)
      {
        TempData["ErrorMessage"] = "Invalid special request ID.";

        return RedirectToAction(nameof(Index));
      }

      try
      {
        var specialRequest = await _specialRequestApiClient.GetRequestById(id, cancellationToken);

        if (specialRequest is null)
        {
          TempData["ErrorMessage"] = "Special request was not found.";

          return RedirectToAction(nameof(Index));
        }

        var model = new UpdateSpecialRequestRequest
        {
          RequestType = specialRequest.RequestType,
          Description = specialRequest.Description,
          Status = specialRequest.Status
        };

        ViewBag.SpecialRequestId = specialRequest.SpecialRequestId;
        ViewBag.BookingId = specialRequest.BookingId;

        return View(model);
      }
      catch (HttpRequestException exception)
      {
        Console.WriteLine(exception.Message);
        TempData["ErrorMessage"] = "Unable to connect to the Booking microservice.";

        return RedirectToAction(nameof(Index));
      }
    }

    // POST: /SpecialRequest/Edit/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, Guid bookingId, UpdateSpecialRequestRequest request, CancellationToken cancellationToken)
    {
      if (id == Guid.Empty)
      {
        TempData["ErrorMessage"] = "Invalid special request ID.";

        if (bookingId != Guid.Empty)
        {
          return RedirectToAction(nameof(Index), new { bookingId });
        }

        return RedirectToAction(nameof(Index));
      }

      if (!ModelState.IsValid)
      {
        ViewBag.SpecialRequestId = id;
        ViewBag.BookingId = bookingId;
        return View(request);
      }

      try
      {
        var updated = await _specialRequestApiClient.UpdateRequest(id, request, cancellationToken);

        if (!updated)
        {
          TempData["ErrorMessage"] = "Special request was not found.";

          if (bookingId != Guid.Empty)
          {
            return RedirectToAction(nameof(Index), new { bookingId });
          }

          return RedirectToAction(nameof(Index));
        }

        TempData["SuccessMessage"] = "Special request updated successfully.";

        if (bookingId != Guid.Empty)
        {
          return RedirectToAction(nameof(Index), new { bookingId });
        }

        return RedirectToAction(nameof(Index));
      }
      catch (HttpRequestException exception)
      {
        Console.WriteLine(exception.Message);
        ModelState.AddModelError(string.Empty, "Unable to connect to the Booking microservice.");
        ViewBag.SpecialRequestId = id;
        ViewBag.BookingId = bookingId;

        return View(request);
      }
    }

    // POST: /SpecialRequest/Delete/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id, Guid bookingId, CancellationToken cancellationToken)
    {
      if (id == Guid.Empty)
      {
        TempData["ErrorMessage"] = "Invalid special request ID.";

        return RedirectToAction(nameof(Index));
      }

      try
      {
        var deleted = await _specialRequestApiClient.DeleteRequest(id, cancellationToken);

        if (!deleted)
        {
          TempData["ErrorMessage"] = "Special request was not found.";

          return RedirectAfterDelete(bookingId);
        }

        TempData["SuccessMessage"] = "Special request deleted successfully.";
      }
      catch (HttpRequestException exception)
      {
        Console.WriteLine(exception.Message);
        TempData["ErrorMessage"] = "Unable to connect to the Booking microservice.";
      }

      return RedirectAfterDelete(bookingId);
    }

  private IActionResult RedirectAfterDelete(Guid bookingId)
    {
      if (bookingId != Guid.Empty)
      {
        return RedirectToAction(
            nameof(Index),
            new { bookingId });
      }

      return RedirectToAction(nameof(Index));
    }
  }
}
