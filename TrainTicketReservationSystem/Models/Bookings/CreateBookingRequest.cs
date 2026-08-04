using System.ComponentModel.DataAnnotations;

namespace TrainTicketReservationSystem.Models.Bookings
{
  public class CreateBookingRequest
  {
    public Guid BookingId { get; set; }
    public DateTime Date { get; set; }
    public DateTime DepartureTime { get; set; }
    public string DepartureStation { get; set; }
    public string DestinationStation { get; set; }
    public string SeatNumber { get; set; } = string.Empty;
    public string Route { get; set; }
    public decimal Price { get; set; }
    public string? SpecialRequest { get; set; }
    public bool IsRecurring { get; set; }
    public string? RecurringType { get; set; }
    public string ClassType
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
