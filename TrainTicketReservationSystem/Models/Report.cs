namespace TrainTicketReservationSystem.Models
{
  public class Report
  {
    public int TotalBookings { get; set; }
    public int RecurringBookings { get; set; }
    public int NormalBookings { get; set; }
    public decimal TotalRevenue { get; set; }
    public List<RouteReport> RouteReports { get; set; } = new();
    public List<string> ChartLabels { get; set; } = new();
    public List<int> ChartValues { get; set; } = new();
    public List<string> RouteLabels { get; set; } = new();
    public List<int> RouteCounts { get; set; } = new();
  }
}

public class RouteReport
{
  public string Route { get; set; }
  public int BookingCount { get; set; }
  public decimal Revenue { get; set; }
}
