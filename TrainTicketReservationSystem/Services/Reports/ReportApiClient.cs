using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using TrainTicketReservationSystem.Models.Reports;

namespace TrainTicketReservationSystem.Services.Reports
{
  public sealed class ReportApiClient
      : IReportApiClient
  {
    private readonly HttpClient _httpClient;
    private readonly ILogger<ReportApiClient> _logger;

    public ReportApiClient(
        HttpClient httpClient,
        ILogger<ReportApiClient> logger)
    {
      _httpClient = httpClient;
      _logger = logger;
    }

    public async Task<ReportJobDto>
        QueueWeeklyReportAsync(
            CreateWeeklyReportRequest request,
            CancellationToken cancellationToken = default)
    {
      ArgumentNullException.ThrowIfNull(request);

      using var response =
          await _httpClient.PostAsJsonAsync(
              "api/reports/weekly",
              request,
              cancellationToken);

      if (response.StatusCode !=
          HttpStatusCode.Accepted)
      {
        await ThrowApiExceptionAsync(
            response,
            cancellationToken);
      }

      var reportJob =
          await response.Content
              .ReadFromJsonAsync<ReportJobDto>(
                  cancellationToken:
                      cancellationToken);

      if (reportJob is null)
      {
        throw new ReportApiException(
            response.StatusCode,
            new[]
            {
                        "The Booking API returned an empty report-job response."
            });
      }

      return reportJob;
    }

    public async Task<ReportJobDto?>
        GetReportJobAsync(
            Guid reportJobId,
            CancellationToken cancellationToken = default)
    {
      ValidateJobId(reportJobId);

      using var response =
          await _httpClient.GetAsync(
              $"api/reports/jobs/{reportJobId}",
              cancellationToken);

      if (response.StatusCode ==
          HttpStatusCode.NotFound)
      {
        return null;
      }

      if (!response.IsSuccessStatusCode)
      {
        await ThrowApiExceptionAsync(
            response,
            cancellationToken);
      }

      return await response.Content
          .ReadFromJsonAsync<ReportJobDto>(
              cancellationToken:
                  cancellationToken);
    }

    public async Task<ReportDownloadResult>
        DownloadReportAsync(
            Guid reportJobId,
            CancellationToken cancellationToken = default)
    {
      ValidateJobId(reportJobId);

      using var response =
          await _httpClient.GetAsync(
              $"api/reports/jobs/{reportJobId}/download",
              HttpCompletionOption.ResponseHeadersRead,
              cancellationToken);

      if (!response.IsSuccessStatusCode)
      {
        await ThrowApiExceptionAsync(
            response,
            cancellationToken);
      }

      var content =
          await response.Content
              .ReadAsByteArrayAsync(
                  cancellationToken);

      var contentType =
          response.Content.Headers.ContentType?
              .MediaType
          ?? "application/json";

      var fileName =
          response.Content.Headers
              .ContentDisposition?
              .FileNameStar
          ?? response.Content.Headers
              .ContentDisposition?
              .FileName
          ?? $"weekly-report-{reportJobId:N}.json";

      fileName =
          fileName.Trim('"');

      return new ReportDownloadResult
      {
        Content = content,
        ContentType = contentType,
        FileName = fileName
      };
    }

    private async Task ThrowApiExceptionAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
      var errors =
          await ReadApiErrorsAsync(
              response,
              cancellationToken);

      _logger.LogWarning(
          "Report API request failed with status code {StatusCode}. Errors: {Errors}",
          (int)response.StatusCode,
          string.Join(" | ", errors));

      throw new ReportApiException(
          response.StatusCode,
          errors);
    }

    private static async Task<IReadOnlyList<string>>
        ReadApiErrorsAsync(
            HttpResponseMessage response,
            CancellationToken cancellationToken)
    {
      var errors = new List<string>();

      try
      {
        var json =
            await response.Content
                .ReadAsStringAsync(
                    cancellationToken);

        if (!string.IsNullOrWhiteSpace(json))
        {
          using var document =
              JsonDocument.Parse(json);

          var root =
              document.RootElement;

          if (root.TryGetProperty(
                  "errors",
                  out var validationErrors) &&
              validationErrors.ValueKind ==
                  JsonValueKind.Object)
          {
            foreach (var property in
                     validationErrors
                         .EnumerateObject())
            {
              if (property.Value.ValueKind !=
                  JsonValueKind.Array)
              {
                continue;
              }

              foreach (var error in
                       property.Value
                           .EnumerateArray())
              {
                var message =
                    error.GetString();

                if (!string.IsNullOrWhiteSpace(
                        message))
                {
                  errors.Add(message);
                }
              }
            }
          }

          if (root.TryGetProperty(
                  "detail",
                  out var detail))
          {
            var message =
                detail.GetString();

            if (!string.IsNullOrWhiteSpace(
                    message))
            {
              errors.Add(message);
            }
          }

          if (errors.Count == 0 &&
              root.TryGetProperty(
                  "title",
                  out var title))
          {
            var message =
                title.GetString();

            if (!string.IsNullOrWhiteSpace(
                    message))
            {
              errors.Add(message);
            }
          }
        }
      }
      catch (JsonException)
      {
        // Use the fallback message below.
      }

      if (errors.Count == 0)
      {
        errors.Add(
            $"The Report API request failed with status code {(int)response.StatusCode}.");
      }

      return errors
          .Distinct(
              StringComparer.OrdinalIgnoreCase)
          .ToList();
    }

    private static void ValidateJobId(
        Guid reportJobId)
    {
      if (reportJobId == Guid.Empty)
      {
        throw new ArgumentException(
            "A valid report job ID is required.",
            nameof(reportJobId));
      }
    }
  }
}