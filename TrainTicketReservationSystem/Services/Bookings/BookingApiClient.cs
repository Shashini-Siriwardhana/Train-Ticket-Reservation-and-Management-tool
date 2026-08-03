using System.Net;
using TrainTicketReservationSystem.Models.Bookings;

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
  }
}
