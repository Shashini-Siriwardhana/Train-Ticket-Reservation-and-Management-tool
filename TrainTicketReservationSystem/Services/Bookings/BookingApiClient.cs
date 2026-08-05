using System.Net;
using Azure.Core;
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

    public async Task<IReadOnlyList<BookingDto>> GetAllBookings()
    {
      var response = await _httpClient.GetFromJsonAsync<List<BookingDto>>("api/Bookings");

      if (response is null) 
      { 
        return new List<BookingDto>();
      }
      return response;
    }

    public async Task<BookingDto?> GetBookingById(Guid id)
    {
      var response = await _httpClient.GetAsync($"api/Bookings/{id}");
      if (response.StatusCode == HttpStatusCode.NotFound)
      {
        return null;
      }
      response.EnsureSuccessStatusCode();
      return await response.Content.ReadFromJsonAsync<BookingDto>();
    }

    public async Task<BookingDto?> CreateBooking(CreateBookingRequest request)
    {
      var response = await _httpClient.PostAsJsonAsync($"api/Bookings", request);
      response.EnsureSuccessStatusCode();
      return await response.Content.ReadFromJsonAsync<BookingDto>();
    }

    public async Task<bool> DeleteBooking(Guid id)
    {
      var response = await _httpClient.DeleteAsync($"api/Bookings/{id}");
      return response.IsSuccessStatusCode;
    }

    public async Task<BookingDto?> EditBooking(Guid id, CreateBookingRequest request)
    {
      var response = await _httpClient.PutAsJsonAsync($"api/Bookings/{id}", request);
      if (response.StatusCode == HttpStatusCode.NotFound)
      {
        return null;
      }

      if (!response.IsSuccessStatusCode)
      {
        var errorContent =
            await response.Content.ReadAsStringAsync();

        throw new HttpRequestException(
            $"Booking API returned " +
            $"{(int)response.StatusCode} " +
            $"{response.StatusCode}. " +
            $"{errorContent}",
            null,
            response.StatusCode);
      }
      return await response.Content.ReadFromJsonAsync<BookingDto>();
    }

    public async Task<IReadOnlyList<SeatOptionDto>> GetAvailableSeats(Guid scheduleId, string classType)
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
  }
}
