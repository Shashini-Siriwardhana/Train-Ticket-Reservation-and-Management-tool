namespace TrainTicketReservationSystem.Models
{
  public class Schedule
  {
    public int ScheduleId { get; set; }

    public DateTime JourneyDate { get; set; }

    public string TrainName { get; set; }

    public string DepartureStation { get; set; }

    public string DestinationStation { get; set; }

    public TimeSpan DepartureTime { get; set; }

    public TimeSpan ArrivalTime { get; set; }
  }
}
