namespace RealEstateAdmin.Services;

public class DashboardStatistics
{
    public int TotalProperties { get; set; }
    public int TotalUsers { get; set; }
    public int UnreadMessages { get; set; }
    public int ActiveListings { get; set; }
    public decimal TotalRevenue { get; set; }
}

public interface IStatisticsService
{
    Task<DashboardStatistics> GetDashboardStatisticsAsync();
}