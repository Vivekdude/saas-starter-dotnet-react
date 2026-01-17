using System.ComponentModel.DataAnnotations;

namespace SaaSStarterKit.Core.DTOs;

public class CreateSubscriptionRequest
{
    [Required]
    public Guid PlanId { get; set; }
}
