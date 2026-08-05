using TrainTicketReservationSystem.Models.Journeys;

namespace TrainTicketReservationSystem.Services.Journeys
{
  public interface IJourneyApiClient
  {
    Task<IReadOnlyList<RouteOptionDto>> GetRoutes();
    Task<IReadOnlyList<StationOptionDto>> GetStations(Guid routeId);
    Task<IReadOnlyList<ScheduleOptionDto>> GetSchedules(Guid routeId, DateTime date);
  }
}
