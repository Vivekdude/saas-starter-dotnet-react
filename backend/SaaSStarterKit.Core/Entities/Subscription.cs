using SaaSStarterKit.Core.Enums;

namespace SaaSStarterKit.Core.Entities;

public class Subscription : BaseEntity
{
    public Guid UserId { get; set; }
    public Guid PlanId { get; set; }
    public SubscriptionStatus Status { get; set; } = SubscriptionStatus.Active;
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public DateTime? CancelledAt { get; set; }
    public string? PaymentId { get; set; }

    public virtual User User { get; set; } = null!;
    public virtual SubscriptionPlan Plan { get; set; } = null!;
}
