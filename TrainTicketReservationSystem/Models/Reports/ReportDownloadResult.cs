namespace TrainTicketReservationSystem.Models.Reports
{
  public sealed class ReportDownloadResult
  {
    public byte[] Content { get; set; }
        = Array.Empty<byte>();

    public string ContentType { get; set; }
        = "application/json";

    public string FileName { get; set; }
        = "weekly-report.json";
  }
}