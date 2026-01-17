using SaaSStarterKit.Core.Entities;

namespace SaaSStarterKit.Core.Interfaces;

public interface ISubscriptionRepository : IRepository<Subscription>
{
    Task<Subscription?> GetActiveSubscriptionByUserIdAsync(Guid userId);
    Task<IEnumerable<Subscription>> GetSubscriptionsByUserIdAsync(Guid userId);
    Task<IEnumerable<Subscription>> GetExpiringSubscriptionsAsync(int daysUntilExpiry);
}
