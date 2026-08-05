using System.Net;
using TrainTicketReservationSystem.Models.SpecialRequests;

namespace TrainTicketReservationSystem.Services.SpecialRequests
{
  public class SpecialRequestApiClient :ISpecialRequestApiClient
  {
    private readonly HttpClient _httpClient;
    public SpecialRequestApiClient(HttpClient httpClient)
    {
      _httpClient = httpClient;
    }

    public async Task<IReadOnlyList<SpecialRequestDto>> GetAllRequests(CancellationToken cancellationToken = default)
    {
      var requests = await _httpClient.GetFromJsonAsync<List<SpecialRequestDto>>("api/special-requests", cancellationToken);

      return requests ?? new List<SpecialRequestDto>();
    }

    public async Task<SpecialRequestDto?> GetRequestById(Guid id, CancellationToken cancellationToken = default)
    {
      var response = await _httpClient.GetAsync($"api/special-requests/{id}", cancellationToken);

      if (response.StatusCode == HttpStatusCode.NotFound)
      {
        return null;
      }

      response.EnsureSuccessStatusCode();

      return await response.Content.ReadFromJsonAsync<SpecialRequestDto>(cancellationToken: cancellationToken);
    }

    public async Task<IReadOnlyList<SpecialRequestDto>> GetRequestByBookingId(Guid bookingId, CancellationToken cancellationToken = default)
    {
      var requests = await _httpClient.GetFromJsonAsync<List<SpecialRequestDto>>($"api/special-requests/booking/{bookingId}", cancellationToken);

      return requests ?? new List<SpecialRequestDto>();
    }

    public async Task<SpecialRequestDto?> CreateRequest(CreateSpecialRequestRequest request, CancellationToken cancellationToken = default)
    {
      var response = await _httpClient.PostAsJsonAsync("api/special-requests", request, cancellationToken);

      // The Booking API returns 404 when BookingId does not exist.
      if (response.StatusCode == HttpStatusCode.NotFound)
      {
        return null;
      }

      response.EnsureSuccessStatusCode();

      return await response.Content.ReadFromJsonAsync<SpecialRequestDto>(cancellationToken: cancellationToken);
    }

    public async Task<bool> UpdateRequest(Guid id, UpdateSpecialRequestRequest request, CancellationToken cancellationToken = default)
    {
      var response = await _httpClient.PutAsJsonAsync($"api/special-requests/{id}", request, cancellationToken);

      if (response.StatusCode == HttpStatusCode.NotFound)
      {
        return false;
      }

      response.EnsureSuccessStatusCode();

      return true;
    }

    public async Task<bool> DeleteRequest(Guid id, CancellationToken cancellationToken = default)
    {
      var response = await _httpClient.DeleteAsync($"api/special-requests/{id}", cancellationToken);

      if (response.StatusCode == HttpStatusCode.NotFound)
      {
        return false;
      }

      response.EnsureSuccessStatusCode();

      return true;
    }
  }
}
