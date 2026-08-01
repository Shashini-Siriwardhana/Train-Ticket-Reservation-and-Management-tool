using System.ComponentModel.DataAnnotations;

namespace TrainTicketReservationSystem.Models
{
  public class Booking
  {
    public int BookingId { get; set; }

    [Required(ErrorMessage = "Journey date is required")]
    public DateTime Date { get; set; }

    [Required(ErrorMessage = "Departure time is required")]
    public DateTime DepartureTime { get; set; }

    [Required(ErrorMessage = "Departure station is required")]
    public required string DepartureStation { get; set; }

    [Required(ErrorMessage = "Destination station is required")]
    public required string DestinationStation { get; set; }

    [Required(ErrorMessage = "Seat number is required")]
    public required string SeatNumber { get; set; }

    [Required(ErrorMessage = "Route is required")]
    public required string Route { get; set; }

    public decimal Price { get; set; }
    public string? SpecialRequest { get; set; }
    public bool IsRecurring { get; set; }
    public string? RecurringType { get; set; }
    public required string ClassType { get; set; }

    [Required(ErrorMessage = "Passenger name is required")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Name must be between 3 and 100 characters")]
    public required string PassengerName { get; set; }

    [Required(ErrorMessage = "NIC number is required")]
    [RegularExpression(
        @"^([0-9]{9}[vVxX]|[0-9]{12})$",
        ErrorMessage = "Enter a valid NIC number")]
    public required string NIC { get; set; }

    [Required(ErrorMessage = "Telephone number is required")]
    [RegularExpression(
        @"^(07[0-9]{8})$",
        ErrorMessage = "Enter a valid Sri Lankan mobile number")]
    public required string TelephoneNo { get; set; }

    [Required(ErrorMessage = "Address is required")]
    [StringLength(250, MinimumLength = 5, ErrorMessage = "Address must be between 5 and 250 characters")]
    public required string Address { get; set; }
  }
}
