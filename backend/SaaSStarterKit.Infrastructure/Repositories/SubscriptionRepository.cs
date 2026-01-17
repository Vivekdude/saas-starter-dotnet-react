using Microsoft.EntityFrameworkCore;
using SaaSStarterKit.Core.Entities;
using SaaSStarterKit.Core.Enums;
using SaaSStarterKit.Core.Interfaces;
using SaaSStarterKit.Infrastructure.Data;

namespace SaaSStarterKit.Infrastructure.Repositories;

public class SubscriptionRepository : Repository<Subscription>, ISubscriptionRepository
{
    public SubscriptionRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<Subscription?> GetActiveSubscriptionByUserIdAsync(Guid userId)
    {
        return await _dbSet
            .Include(s => s.Plan)
            .FirstOrDefaultAsync(s => s.UserId == userId && s.Status == SubscriptionStatus.Active);
    }

    public async Task<IEnumerable<Subscription>> GetSubscriptionsByUserIdAsync(Guid userId)
    {
        return await _dbSet
            .Include(s => s.Plan)
            .Where(s => s.UserId == userId)
            .OrderByDescending(s => s.StartDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<Subscription>> GetExpiringSubscriptionsAsync(int daysUntilExpiry)
    {
        var expiryDate = DateTime.UtcNow.AddDays(daysUntilExpiry);
        return await _dbSet
            .Include(s => s.User)
            .Include(s => s.Plan)
            .Where(s => s.Status == SubscriptionStatus.Active && s.EndDate != null && s.EndDate <= expiryDate)
            .ToListAsync();
    }
}
