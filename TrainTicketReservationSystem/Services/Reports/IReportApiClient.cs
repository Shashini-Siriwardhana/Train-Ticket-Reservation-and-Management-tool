using TrainTicketReservationSystem.Models.Reports;

namespace TrainTicketReservationSystem.Services.Reports
{
  public interface IReportApiClient
  {
    Task<ReportJobDto> QueueWeeklyReportAsync(
        CreateWeeklyReportRequest request,
        CancellationToken cancellationToken = default);

    Task<ReportJobDto?> GetReportJobAsync(
        Guid reportJobId,
        CancellationToken cancellationToken = default);

    Task<ReportDownloadResult> DownloadReportAsync(
        Guid reportJobId,
        CancellationToken cancellationToken = default);
  }
}