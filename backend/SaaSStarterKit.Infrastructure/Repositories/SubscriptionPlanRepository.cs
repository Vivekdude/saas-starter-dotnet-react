using Microsoft.EntityFrameworkCore;
using SaaSStarterKit.Core.Entities;
using SaaSStarterKit.Core.Interfaces;
using SaaSStarterKit.Infrastructure.Data;

namespace SaaSStarterKit.Infrastructure.Repositories;

public class SubscriptionPlanRepository : Repository<SubscriptionPlan>, ISubscriptionPlanRepository
{
    public SubscriptionPlanRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<SubscriptionPlan>> GetActivePlansAsync()
    {
        return await _dbSet
            .Where(p => p.IsActive)
            .OrderBy(p => p.SortOrder)
            .ToListAsync();
    }
}
