using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SaaSStarterKit.Core.DTOs;
using SaaSStarterKit.Core.Enums;
using SaaSStarterKit.Infrastructure.Data;

namespace SaaSStarterKit.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "AdminOnly")]
public class DashboardController : ControllerBase
{
    private readonly AppDbContext _context;

    public DashboardController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<DashboardDto>> GetDashboard()
    {
        var now = DateTime.UtcNow;
        var startOfMonth = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);

        // Get metrics
        var totalUsers = await _context.Users.CountAsync();
        var activeSubscriptions = await _context.Subscriptions
            .CountAsync(s => s.Status == SubscriptionStatus.Active);
        var newUsersThisMonth = await _context.Users
            .CountAsync(u => u.CreatedAt >= startOfMonth);

        // Calculate monthly revenue
        var monthlyRevenue = await _context.Subscriptions
            .Where(s => s.Status == SubscriptionStatus.Active && s.StartDate >= startOfMonth)
            .Join(_context.SubscriptionPlans, s => s.PlanId, p => p.Id, (s, p) => p.Price)
            .SumAsync();

        // Revenue chart data (last 6 months)
        var revenueChart = new List<ChartDataPoint>();
        for (int i = 5; i >= 0; i--)
        {
            var monthStart = now.AddMonths(-i);
            var month = new DateTime(monthStart.Year, monthStart.Month, 1, 0, 0, 0, DateTimeKind.Utc);
            var monthEnd = month.AddMonths(1);

            var revenue = await _context.Subscriptions
                .Where(s => s.StartDate >= month && s.StartDate < monthEnd)
                .Join(_context.SubscriptionPlans, s => s.PlanId, p => p.Id, (s, p) => p.Price)
                .SumAsync();

            revenueChart.Add(new ChartDataPoint
            {
                Label = month.ToString("MMM yyyy"),
                Value = revenue
            });
        }

        // User growth chart (last 6 months)
        var userGrowthChart = new List<ChartDataPoint>();
        for (int i = 5; i >= 0; i--)
        {
            var monthStart = now.AddMonths(-i);
            var month = new DateTime(monthStart.Year, monthStart.Month, 1, 0, 0, 0, DateTimeKind.Utc);
            var monthEnd = month.AddMonths(1);

            var userCount = await _context.Users
                .CountAsync(u => u.CreatedAt >= month && u.CreatedAt < monthEnd);

            userGrowthChart.Add(new ChartDataPoint
            {
                Label = month.ToString("MMM yyyy"),
                Value = userCount
            });
        }

        // Recent activity
        var recentActivity = await _context.AuditLogs
            .Include(a => a.User)
            .OrderByDescending(a => a.CreatedAt)
            .Take(10)
            .Select(a => new RecentActivityDto
            {
                Id = a.Id,
                Action = a.Action,
                UserName = a.User != null ? a.User.FirstName + " " + a.User.LastName : "System",
                Timestamp = a.CreatedAt
            })
            .ToListAsync();

        return Ok(new DashboardDto
        {
            TotalUsers = totalUsers,
            ActiveSubscriptions = activeSubscriptions,
            MonthlyRevenue = monthlyRevenue,
            NewUsersThisMonth = newUsersThisMonth,
            RevenueChart = revenueChart,
            UserGrowthChart = userGrowthChart,
            RecentActivity = recentActivity
        });
    }

    [HttpGet("stats")]
    public async Task<ActionResult> GetQuickStats()
    {
        var totalUsers = await _context.Users.CountAsync();
        var activeSubscriptions = await _context.Subscriptions
            .CountAsync(s => s.Status == SubscriptionStatus.Active);

        var planDistribution = await _context.Subscriptions
            .Where(s => s.Status == SubscriptionStatus.Active)
            .GroupBy(s => s.Plan.Name)
            .Select(g => new { Plan = g.Key, Count = g.Count() })
            .ToListAsync();

        return Ok(new
        {
            TotalUsers = totalUsers,
            ActiveSubscriptions = activeSubscriptions,
            PlanDistribution = planDistribution
        });
    }
}
