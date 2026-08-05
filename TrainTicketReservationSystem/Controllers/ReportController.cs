using Microsoft.AspNetCore.Mvc;
using TrainTicketReservationSystem.Models.Reports;
using TrainTicketReservationSystem.Services.Reports;

namespace TrainTicketReservationSystem.Controllers
{
  public sealed class ReportController : Controller
  {
    private readonly IReportApiClient _reportApiClient;
    private readonly ILogger<ReportController> _logger;

    public ReportController(
        IReportApiClient reportApiClient,
        ILogger<ReportController> logger)
    {
      _reportApiClient = reportApiClient;
      _logger = logger;
    }

    /// <summary>
    /// Displays the weekly-report request form.
    /// </summary>
    [HttpGet]
    public IActionResult Index()
    {
      var today = DateTime.Today;

      var model = new CreateWeeklyReportRequest
      {
        FromDate = today.AddDays(-7),
        ToDate = today
      };

      return View(model);
    }

    /// <summary>
    /// Sends the report request to the Booking API.
    /// The Booking API queues the job and returns 202 Accepted.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Generate(
        CreateWeeklyReportRequest request,
        CancellationToken cancellationToken)
    {
      ValidateDateRange(request);

      if (!ModelState.IsValid)
      {
        return View("Index", request);
      }

      try
      {
        var reportJob =
            await _reportApiClient.QueueWeeklyReportAsync(
                request,
                cancellationToken);

        TempData["SuccessMessage"] =
            "The report was queued successfully.";

        return RedirectToAction(
            nameof(Status),
            new
            {
              id = reportJob.ReportJobId
            });
      }
      catch (ReportApiException exception)
      {
        foreach (var error in exception.Errors)
        {
          ModelState.AddModelError(
              string.Empty,
              error);
        }

        return View("Index", request);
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
            "The Booking API could not be reached while queueing a report.");

        ModelState.AddModelError(
            string.Empty,
            "The Report service is temporarily unavailable. Please try again.");

        return View("Index", request);
      }
    }

    /// <summary>
    /// Displays the progress page for a report job.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Status(
        Guid id,
        CancellationToken cancellationToken)
    {
      if (id == Guid.Empty)
      {
        TempData["ErrorMessage"] =
            "A valid report job ID is required.";

        return RedirectToAction(nameof(Index));
      }

      try
      {
        var reportJob =
            await _reportApiClient.GetReportJobAsync(
                id,
                cancellationToken);

        if (reportJob is null)
        {
          TempData["ErrorMessage"] =
              "The requested report job was not found.";

          return RedirectToAction(nameof(Index));
        }

        return View(reportJob);
      }
      catch (ReportApiException exception)
      {
        TempData["ErrorMessage"] =
            exception.Errors.FirstOrDefault()
            ?? "The report status could not be loaded.";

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
            "The Booking API could not be reached while loading report job {ReportJobId}.",
            id);

        TempData["ErrorMessage"] =
            "The Report service is temporarily unavailable.";

        return RedirectToAction(nameof(Index));
      }
    }

    /// <summary>
    /// Called by JavaScript every two seconds.
    /// Returns the latest report-job state as JSON.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetStatus(
        Guid id,
        CancellationToken cancellationToken)
    {
      if (id == Guid.Empty)
      {
        return BadRequest(
            new
            {
              message =
                    "A valid report job ID is required."
            });
      }

      try
      {
        var reportJob =
            await _reportApiClient.GetReportJobAsync(
                id,
                cancellationToken);

        if (reportJob is null)
        {
          return NotFound(
              new
              {
                message =
                      "The report job was not found."
              });
        }

        return Json(reportJob);
      }
      catch (ReportApiException exception)
      {
        _logger.LogWarning(
            exception,
            "The Report API rejected the status request for job {ReportJobId}.",
            id);

        return StatusCode(
            StatusCodes.Status502BadGateway,
            new
            {
              message =
                    exception.Errors.FirstOrDefault()
                    ?? "The report status could not be loaded."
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
            "The Booking API could not be reached while polling report job {ReportJobId}.",
            id);

        return StatusCode(
            StatusCodes.Status503ServiceUnavailable,
            new
            {
              message =
                    "The Report service is temporarily unavailable."
            });
      }
    }

    /// <summary>
    /// Downloads the report through the Booking API.
    /// The MVC application never accesses the API's report
    /// directory directly.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Download(
        Guid id,
        CancellationToken cancellationToken)
    {
      if (id == Guid.Empty)
      {
        TempData["ErrorMessage"] =
            "A valid report job ID is required.";

        return RedirectToAction(nameof(Index));
      }

      try
      {
        var result =
            await _reportApiClient.DownloadReportAsync(
                id,
                cancellationToken);

        return File(
            result.Content,
            result.ContentType,
            result.FileName);
      }
      catch (ReportApiException exception)
      {
        TempData["ErrorMessage"] =
            exception.Errors.FirstOrDefault()
            ?? "The report could not be downloaded.";

        return RedirectToAction(
            nameof(Status),
            new
            {
              id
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
            "The Booking API could not be reached while downloading report job {ReportJobId}.",
            id);

        TempData["ErrorMessage"] =
            "The Report service is temporarily unavailable.";

        return RedirectToAction(
            nameof(Status),
            new
            {
              id
            });
      }
    }

    private void ValidateDateRange(
        CreateWeeklyReportRequest request)
    {
      if (!request.FromDate.HasValue ||
          !request.ToDate.HasValue)
      {
        return;
      }

      var fromDate =
          request.FromDate.Value.Date;

      var toDate =
          request.ToDate.Value.Date;

      if (fromDate > toDate)
      {
        ModelState.AddModelError(
            nameof(request.ToDate),
            "To Date cannot be earlier than From Date.");
      }

      if (toDate >
          fromDate.AddYears(5))
      {
        ModelState.AddModelError(
            nameof(request.ToDate),
            "The report period cannot exceed five years.");
      }
    }
  }
}