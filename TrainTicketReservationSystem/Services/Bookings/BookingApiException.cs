using System.Net;

namespace TrainTicketReservationSystem.Services.Bookings
{
  public sealed class BookingApiException : Exception
  {
    public BookingApiException(
        HttpStatusCode statusCode,
        IReadOnlyList<string> errors)
        : base(
            errors.FirstOrDefault()
            ?? "The booking operation failed.")
    {
      StatusCode = statusCode;
      Errors = errors;
    }

    public HttpStatusCode StatusCode { get; }

    public IReadOnlyList<string> Errors { get; }
  }
}