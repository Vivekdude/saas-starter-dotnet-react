using SaaSStarterKit.Core.Enums;

namespace SaaSStarterKit.Core.Entities;

public class SubscriptionPlan : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public BillingCycle BillingCycle { get; set; }
    public string Features { get; set; } = "[]";
    public bool IsActive { get; set; } = true;
    public int SortOrder { get; set; }

    public virtual ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
}
