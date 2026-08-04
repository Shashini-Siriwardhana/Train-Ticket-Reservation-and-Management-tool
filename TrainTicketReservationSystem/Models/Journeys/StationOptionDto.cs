namespace TrainTicketReservationSystem.Models.Journeys
{
  public class StationOptionDto
  {
    public Guid StationId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int StopOrder { get; set; }
  }
}
