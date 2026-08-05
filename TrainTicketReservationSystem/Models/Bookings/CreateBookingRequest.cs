using System.ComponentModel.DataAnnotations;

namespace TrainTicketReservationSystem.Models.Bookings
{
  public sealed class CreateBookingRequest
  {
    public Guid BookingId { get; set; }
    [Required(ErrorMessage = "Journey date is required")]
    public DateTime Date { get; set; }

    [Required(ErrorMessage = "Departure time is required")]
    public DateTime DepartureTime { get; set; }

    public Guid RouteId { get; set; }

    public Guid ScheduleId { get; set; }

    public Guid DepartureStationId { get; set; }

    public Guid DestinationStationId { get; set; }

    public Guid SeatId { get; set; }

    [Required]
    public string DepartureStation { get; set; }
        = string.Empty;

    [Required]
    public string DestinationStation { get; set; }
        = string.Empty;

    [Required]
    public string SeatNumber { get; set; }
        = string.Empty;

    [Required]
    public string Route { get; set; }
        = string.Empty;

    [Range(
        typeof(decimal),
        "0.01",
        "1000000",
        ErrorMessage = "Price must be greater than zero")]
    public decimal Price { get; set; }

    public bool IsRecurring { get; set; }

    public string? RecurringType { get; set; }

    [Required(ErrorMessage = "Class is required")]
    public string ClassType { get; set; }
        = string.Empty;

    [Required(ErrorMessage = "Passenger name is required")]
    [StringLength(
        100,
        MinimumLength = 3,
        ErrorMessage =
            "Name must be between 3 and 100 characters")]
    public string PassengerName { get; set; }
        = string.Empty;

    [Required(ErrorMessage = "NIC number is required")]
    [RegularExpression(
        @"^([0-9]{9}[vVxX]|[0-9]{12})$",
        ErrorMessage = "Enter a valid NIC number")]
    public string NIC { get; set; }
        = string.Empty;

    [Required(ErrorMessage = "Telephone number is required")]
    [RegularExpression(
        @"^(07[0-9]{8})$",
        ErrorMessage =
            "Enter a valid Sri Lankan mobile number")]
    public string TelephoneNo { get; set; }
        = string.Empty;

    [StringLength(
        250,
        MinimumLength = 5,
        ErrorMessage =
            "Address must be between 5 and 250 characters")]
    public string Address { get; set; }
        = string.Empty;
  }
}