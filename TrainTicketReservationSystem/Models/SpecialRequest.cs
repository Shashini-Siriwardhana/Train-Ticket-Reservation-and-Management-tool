namespace TrainTicketReservationSystem.Models
{
  public class SpecialRequest
  {
    public int SpecialRequestId { get; set; }

    public int BookingId { get; set; }

    public string Description { get; set; }
  }
}
