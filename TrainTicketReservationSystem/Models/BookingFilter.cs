namespace TrainTicketReservationSystem.Models
{
  public class BookingFilter
  {
    public List<Booking> Bookings { get; set; } = new();
    public string? Search { get; set; }
    public DateTime? Date { get; set; }
    public string? Recurring { get; set; }
  }
}
