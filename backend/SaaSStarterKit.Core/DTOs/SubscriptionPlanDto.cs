using SaaSStarterKit.Core.Enums;

namespace SaaSStarterKit.Core.DTOs;

public class SubscriptionPlanDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public BillingCycle BillingCycle { get; set; }
    public List<string> Features { get; set; } = new();
}
