using System.Net;

namespace TrainTicketReservationSystem.Services.Reports
{
  public sealed class ReportApiException : Exception
  {
    public ReportApiException(
        HttpStatusCode statusCode,
        IReadOnlyList<string> errors)
        : base(
            errors.FirstOrDefault() ??
            "The Report API request failed.")
    {
      StatusCode = statusCode;
      Errors = errors;
    }

    public HttpStatusCode StatusCode { get; }

    public IReadOnlyList<string> Errors { get; }
  }
}