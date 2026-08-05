namespace TrainTicketReservationSystem.Models.Bookings
{
  public class BookingDto
  {
    public Guid BookingId { get; set; }
    public DateTime Date { get; set; }
    public DateTime DepartureTime { get; set; }
    public required string DepartureStation { get; set; }
    public required string DestinationStation { get; set; }
    public required string SeatNumber { get; set; }
    public required string Route { get; set; }
    public decimal Price { get; set; }
    public string? SpecialRequest { get; set; }
    public bool IsRecurring { get; set; }
    public string? RecurringType { get; set; }
    public required string ClassType
    {
      get; set;
    }
    public string PassengerName { get; set; }
    public string NIC { get; set; }
    public string TelephoneNo { get; set; }
    public string Address { get; set; }
    public Guid RouteId { get; set; }
    public Guid ScheduleId { get; set; }
    public Guid SeatId { get; set; }
    public Guid DepartureStationId { get; set; }
    public Guid DestinationStationId { get; set; }
  }
}
