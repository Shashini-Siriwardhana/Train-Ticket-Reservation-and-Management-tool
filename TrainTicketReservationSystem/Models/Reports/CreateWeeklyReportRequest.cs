using System.ComponentModel.DataAnnotations;

namespace TrainTicketReservationSystem.Models.Reports
{
  public sealed class CreateWeeklyReportRequest
  {
    [Required(
        ErrorMessage = "From Date is required.")]
    [DataType(DataType.Date)]
    [Display(Name = "From Date")]
    public DateTime? FromDate { get; set; }

    [Required(
        ErrorMessage = "To Date is required.")]
    [DataType(DataType.Date)]
    [Display(Name = "To Date")]
    public DateTime? ToDate { get; set; }
  }
}