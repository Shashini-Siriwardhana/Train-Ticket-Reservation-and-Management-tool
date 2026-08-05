using System.Net;
using System.Text.Json;
using TrainTicketReservationSystem.Models.Bookings;
using TrainTicketReservationSystem.Models.Journeys;

namespace TrainTicketReservationSystem.Services.Bookings
{
  public class BookingApiClient : IBookingApiClient
  {
    private readonly HttpClient _httpClient;

    public BookingApiClient(HttpClient httpClient)
    {
      _httpClient = httpClient;
    }

    public async Task<IReadOnlyList<BookingDto>> GetAllBookings(CancellationToken cancellationToken = default)
    {
      var response = await _httpClient.GetFromJsonAsync<List<BookingDto>>("api/Bookings");

      if (response is null) 
      { 
        return new List<BookingDto>();
      }
      return response;
    }

    public async Task<BookingDto?> GetBookingById(
    Guid id,
    CancellationToken cancellationToken = default)
    {
      using var response = await _httpClient.GetAsync(
          $"api/Bookings/{id}",
          cancellationToken);

      if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
      {
        return null;
      }

      if (!response.IsSuccessStatusCode)
      {
        var errors = await ReadApiErrorsAsync(
            response,
            cancellationToken);

        throw new BookingApiException(
            response.StatusCode,
            errors);
      }

      return await response.Content.ReadFromJsonAsync<BookingDto>(
          cancellationToken: cancellationToken);
    }

    public async Task<BookingDto?> CreateBooking(CreateBookingRequest request, CancellationToken cancellationToken = default)
    {
      var response = await _httpClient.PostAsJsonAsync($"api/Bookings", request, cancellationToken);
      if (response.IsSuccessStatusCode)
      {
        return await response.Content.ReadFromJsonAsync<BookingDto>(cancellationToken: cancellationToken);
      }

      var errors = await ReadApiErrorsAsync(response, cancellationToken);

      throw new BookingApiException(response.StatusCode, errors);
    }

    public async Task<bool> DeleteBooking(
    Guid id,
    CancellationToken cancellationToken = default)
    {
      using var response = await _httpClient.DeleteAsync(
          $"api/Bookings/{id}",
          cancellationToken);

      if (response.IsSuccessStatusCode)
      {
        return true;
      }

      var errors = await ReadApiErrorsAsync(
          response,
          cancellationToken);

      throw new BookingApiException(
          response.StatusCode,
          errors);
    }

    public async Task<BookingDto?> EditBooking(
    Guid id,
    CreateBookingRequest request,
    CancellationToken cancellationToken = default)
    {
      using var response = await _httpClient.PutAsJsonAsync(
          $"api/Bookings/{id}",
          request,
          cancellationToken);

      if (!response.IsSuccessStatusCode)
      {
        var errors = await ReadApiErrorsAsync(
            response,
            cancellationToken);

        throw new BookingApiException(
            response.StatusCode,
            errors);
      }

      return await response.Content.ReadFromJsonAsync<BookingDto>(
          cancellationToken: cancellationToken);
    }

    public async Task<IReadOnlyList<SeatOptionDto>> GetAvailableSeats(Guid scheduleId, string classType, CancellationToken cancellationToken = default)
    {
      var encodedClassType = Uri.EscapeDataString(classType);
      var url = $"api/Bookings/available-seats" + $"?scheduleId={scheduleId}" + $"&classType={encodedClassType}";
      var response = await _httpClient.GetFromJsonAsync<List<SeatOptionDto>>(url);
      if (response is null)
      {
        return new List<SeatOptionDto>();
      }
      return response;
    }

    private static async Task<IReadOnlyList<string>>
    ReadApiErrorsAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
      var errors = new List<string>();

      var content = await response.Content
          .ReadAsStringAsync(cancellationToken);

      if (!string.IsNullOrWhiteSpace(content))
      {
        try
        {
          using var document =
              JsonDocument.Parse(content);

          var root = document.RootElement;

          if (root.TryGetProperty(
                  "message",
                  out var messageElement) &&
              messageElement.ValueKind ==
              JsonValueKind.String)
          {
            var message =
                messageElement.GetString();

            if (!string.IsNullOrWhiteSpace(message))
            {
              errors.Add(message);
            }
          }

          if (root.TryGetProperty(
                  "errors",
                  out var errorsElement))
          {
            if (errorsElement.ValueKind ==
                JsonValueKind.Array)
            {
              foreach (var errorElement
                       in errorsElement.EnumerateArray())
              {
                if (errorElement.ValueKind ==
                    JsonValueKind.String)
                {
                  var error =
                      errorElement.GetString();

                  if (!string.IsNullOrWhiteSpace(error))
                  {
                    errors.Add(error);
                  }
                }
              }
            }
            else if (
                errorsElement.ValueKind ==
                JsonValueKind.Object)
            {
              /*
               * Supports ASP.NET validation responses:
               *
               * "errors": {
               *   "NIC": ["NIC is required."]
               * }
               */
              foreach (var property
                       in errorsElement
                           .EnumerateObject())
              {
                if (property.Value.ValueKind !=
                    JsonValueKind.Array)
                {
                  continue;
                }

                foreach (var errorElement
                         in property.Value
                             .EnumerateArray())
                {
                  if (errorElement.ValueKind ==
                      JsonValueKind.String)
                  {
                    var error =
                        errorElement.GetString();

                    if (!string.IsNullOrWhiteSpace(
                            error))
                    {
                      errors.Add(error);
                    }
                  }
                }
              }
            }
          }
        }
        catch (JsonException)
        {
          // The API response was not JSON.
          errors.Add(content);
        }
      }

      if (errors.Count == 0)
      {
        errors.Add(
            response.StatusCode switch
            {
              HttpStatusCode.BadRequest =>
                  "Check the booking information and try again.",

              HttpStatusCode.Conflict =>
                  "The selected seat has already been booked.",

              HttpStatusCode.ServiceUnavailable =>
                  "The booking service is temporarily unavailable.",

              _ =>
                  "The booking operation could not be completed."
            });
      }

      return errors
          .Distinct(StringComparer.OrdinalIgnoreCase)
          .ToList();
    }
  }
}
