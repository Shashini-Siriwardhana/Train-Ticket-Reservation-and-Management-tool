namespace TrainTicketReservationSystem.Models
{
  public class Booking
  {
    public int BookingId { get; set; }

    public int ScheduleId { get; set; }

    public int SeatId { get; set; }

    public decimal Price { get; set; }

    public string Status { get; set; }
  }
}
