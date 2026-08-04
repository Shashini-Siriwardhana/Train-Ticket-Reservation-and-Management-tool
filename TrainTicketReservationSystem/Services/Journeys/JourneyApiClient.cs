using TrainTicketReservationSystem.Models.Bookings;
using TrainTicketReservationSystem.Models.Journeys;

namespace TrainTicketReservationSystem.Services.Journeys
{
  public class JourneyApiClient : IJourneyApiClient
  {
    private readonly HttpClient _httpClient;

    public JourneyApiClient(HttpClient httpClient)
    {
      _httpClient = httpClient;
    }

    public async Task<IReadOnlyList<RouteOptionDto>> GetRoutes()
    {
      var response = await _httpClient.GetFromJsonAsync<List<RouteOptionDto>>("api/Routes");

      if (response is null)
      {
        return new List<RouteOptionDto>();
      }
      return response;
    }

    public async Task<IReadOnlyList<StationOptionDto>> GetStations(Guid routeId)
    {
      var response = await _httpClient.GetFromJsonAsync<List<StationOptionDto>>($"api/Routes/{routeId}/stations");

      if (response is null)
      {
        return new List<StationOptionDto>();
      }
      return response;
    }

    public async Task<IReadOnlyList<ScheduleOptionDto>> GetSchedules(Guid routeId, DateTime date)
    {
      var formattedDate = date.ToString("yyyy-MM-dd");
      var url = $"api/Schedules" + $"?routeId={routeId}" + $"&date={formattedDate}";
      var response = await _httpClient.GetFromJsonAsync<List<ScheduleOptionDto>>(url);

      if (response is null)
      {
        return new List<ScheduleOptionDto>();
      }
      return response;
    }
  }
}
