using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SaaSStarterKit.Core.DTOs;
using SaaSStarterKit.Core.Entities;
using SaaSStarterKit.Core.Enums;
using SaaSStarterKit.Core.Interfaces;

namespace SaaSStarterKit.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SubscriptionsController : ControllerBase
{
    private readonly ISubscriptionRepository _subscriptionRepository;
    private readonly ISubscriptionPlanRepository _planRepository;
    private readonly IUserRepository _userRepository;
    private readonly IPaymentService _paymentService;
    private readonly IEmailService _emailService;
    private readonly IAuditService _auditService;

    public SubscriptionsController(
        ISubscriptionRepository subscriptionRepository,
        ISubscriptionPlanRepository planRepository,
        IUserRepository userRepository,
        IPaymentService paymentService,
        IEmailService emailService,
        IAuditService auditService)
    {
        _subscriptionRepository = subscriptionRepository;
        _planRepository = planRepository;
        _userRepository = userRepository;
        _paymentService = paymentService;
        _emailService = emailService;
        _auditService = auditService;
    }

    [HttpGet("plans")]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<SubscriptionPlanDto>>> GetPlans()
    {
        var plans = await _planRepository.GetActivePlansAsync();
        return Ok(plans.Select(MapToPlanDto));
    }

    [HttpGet("current")]
    public async Task<ActionResult<SubscriptionDto>> GetCurrentSubscription()
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var subscription = await _subscriptionRepository.GetActiveSubscriptionByUserIdAsync(userId);

        if (subscription == null)
        {
            return NotFound(new { message = "No active subscription" });
        }

        return Ok(MapToSubscriptionDto(subscription));
    }

    [HttpGet("history")]
    public async Task<ActionResult<IEnumerable<SubscriptionDto>>> GetSubscriptionHistory()
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var subscriptions = await _subscriptionRepository.GetSubscriptionsByUserIdAsync(userId);

        return Ok(subscriptions.Select(MapToSubscriptionDto));
    }

    [HttpPost("subscribe")]
    public async Task<ActionResult<SubscriptionDto>> Subscribe([FromBody] CreateSubscriptionRequest request)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var user = await _userRepository.GetByIdAsync(userId);

        if (user == null)
        {
            return NotFound();
        }

        var plan = await _planRepository.GetByIdAsync(request.PlanId);
        if (plan == null || !plan.IsActive)
        {
            return BadRequest(new { message = "Invalid subscription plan" });
        }

        // Check if user already has an active subscription
        var existingSubscription = await _subscriptionRepository.GetActiveSubscriptionByUserIdAsync(userId);
        if (existingSubscription != null)
        {
            existingSubscription.Status = SubscriptionStatus.Cancelled;
            existingSubscription.CancelledAt = DateTime.UtcNow;
            await _subscriptionRepository.UpdateAsync(existingSubscription);
        }

        // Process payment (mock)
        var paymentResult = await _paymentService.CreateSubscriptionAsync(userId.ToString(), plan.Id.ToString());
        if (!paymentResult.Success)
        {
            return BadRequest(new { message = paymentResult.ErrorMessage ?? "Payment failed" });
        }

        var subscription = new Subscription
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            PlanId = plan.Id,
            Status = SubscriptionStatus.Active,
            StartDate = DateTime.UtcNow,
            EndDate = plan.BillingCycle == BillingCycle.Monthly
                ? DateTime.UtcNow.AddMonths(1)
                : DateTime.UtcNow.AddYears(1),
            PaymentId = paymentResult.PaymentId
        };

        await _subscriptionRepository.AddAsync(subscription);

        await _auditService.LogAsync(userId, "Subscribe", "Subscription", subscription.Id,
            newValues: new { plan.Name, plan.Price },
            ipAddress: HttpContext.Connection.RemoteIpAddress?.ToString(),
            userAgent: Request.Headers.UserAgent.ToString());

        await _emailService.SendSubscriptionConfirmationAsync(user.Email, user.FullName, plan.Name);

        if (plan.Price > 0)
        {
            await _emailService.SendPaymentReceiptAsync(user.Email, user.FullName, plan.Price, plan.Name);
        }

        subscription.Plan = plan;
        return Ok(MapToSubscriptionDto(subscription));
    }

    [HttpPost("cancel")]
    public async Task<ActionResult> CancelSubscription()
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var user = await _userRepository.GetByIdAsync(userId);
        var subscription = await _subscriptionRepository.GetActiveSubscriptionByUserIdAsync(userId);

        if (subscription == null)
        {
            return NotFound(new { message = "No active subscription to cancel" });
        }

        if (!string.IsNullOrEmpty(subscription.PaymentId))
        {
            await _paymentService.CancelSubscriptionAsync(subscription.PaymentId);
        }

        subscription.Status = SubscriptionStatus.Cancelled;
        subscription.CancelledAt = DateTime.UtcNow;
        await _subscriptionRepository.UpdateAsync(subscription);

        await _auditService.LogAsync(userId, "CancelSubscription", "Subscription", subscription.Id,
            ipAddress: HttpContext.Connection.RemoteIpAddress?.ToString(),
            userAgent: Request.Headers.UserAgent.ToString());

        await _emailService.SendSubscriptionCancelledAsync(user!.Email, user.FullName);

        return Ok(new { message = "Subscription cancelled successfully" });
    }

    private static SubscriptionPlanDto MapToPlanDto(SubscriptionPlan plan)
    {
        return new SubscriptionPlanDto
        {
            Id = plan.Id,
            Name = plan.Name,
            Description = plan.Description,
            Price = plan.Price,
            BillingCycle = plan.BillingCycle,
            Features = JsonSerializer.Deserialize<List<string>>(plan.Features) ?? new List<string>()
        };
    }

    private static SubscriptionDto MapToSubscriptionDto(Subscription subscription)
    {
        return new SubscriptionDto
        {
            Id = subscription.Id,
            UserId = subscription.UserId,
            Plan = MapToPlanDto(subscription.Plan),
            Status = subscription.Status,
            StartDate = subscription.StartDate,
            EndDate = subscription.EndDate
        };
    }
}
