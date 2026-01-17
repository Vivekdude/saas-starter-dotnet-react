namespace SaaSStarterKit.Core.DTOs;

public class DashboardDto
{
    public int TotalUsers { get; set; }
    public int ActiveSubscriptions { get; set; }
    public decimal MonthlyRevenue { get; set; }
    public int NewUsersThisMonth { get; set; }
    public List<ChartDataPoint> RevenueChart { get; set; } = new();
    public List<ChartDataPoint> UserGrowthChart { get; set; } = new();
    public List<RecentActivityDto> RecentActivity { get; set; } = new();
}

public class ChartDataPoint
{
    public string Label { get; set; } = string.Empty;
    public decimal Value { get; set; }
}

public class RecentActivityDto
{
    public Guid Id { get; set; }
    public string Action { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
}
