using SaaSStarterKit.Core.Entities;

namespace SaaSStarterKit.Core.Interfaces;

public interface ISubscriptionPlanRepository : IRepository<SubscriptionPlan>
{
    Task<IEnumerable<SubscriptionPlan>> GetActivePlansAsync();
}
