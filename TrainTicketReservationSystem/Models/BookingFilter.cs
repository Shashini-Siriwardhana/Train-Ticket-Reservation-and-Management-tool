namespace TrainTicketReservationSystem.Models.Bookings
{
  public class BookingFilter
  {
    public IReadOnlyList<BookingDto> Bookings { get; set; } = new List<BookingDto>();
    public string? Search { get; set; }
    public DateTime? Date { get; set; }
    public string? Recurring { get; set; }
  }
}
