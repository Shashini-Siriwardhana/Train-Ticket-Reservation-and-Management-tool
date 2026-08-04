namespace TrainTicketReservationSystem.Models.Journeys
{
  public class ScheduleOptionDto
  {
    public Guid ScheduleId { get; set; }
    public Guid TrainId { get; set; }
    public string TrainName { get; set; }
        = string.Empty;
    public DateTime DepartureDateTime { get; set; }
  }
}
