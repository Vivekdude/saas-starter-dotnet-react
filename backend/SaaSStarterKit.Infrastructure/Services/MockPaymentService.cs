using Microsoft.Extensions.Logging;
using SaaSStarterKit.Core.Interfaces;

namespace SaaSStarterKit.Infrastructure.Services;

public class MockPaymentService : IPaymentService
{
    private readonly ILogger<MockPaymentService> _logger;

    public MockPaymentService(ILogger<MockPaymentService> logger)
    {
        _logger = logger;
    }

    public Task<PaymentResult> ProcessPaymentAsync(string customerId, decimal amount, string description)
    {
        _logger.LogInformation("Mock Payment - Customer: {CustomerId}, Amount: {Amount}, Description: {Description}",
            customerId, amount, description);

        return Task.FromResult(new PaymentResult
        {
            Success = true,
            PaymentId = $"mock_pay_{Guid.NewGuid():N}"
        });
    }

    public Task<PaymentResult> CreateSubscriptionAsync(string customerId, string planId)
    {
        _logger.LogInformation("Mock Subscription Created - Customer: {CustomerId}, Plan: {PlanId}",
            customerId, planId);

        return Task.FromResult(new PaymentResult
        {
            Success = true,
            PaymentId = $"mock_sub_{Guid.NewGuid():N}"
        });
    }

    public Task<bool> CancelSubscriptionAsync(string subscriptionId)
    {
        _logger.LogInformation("Mock Subscription Cancelled - Subscription: {SubscriptionId}", subscriptionId);
        return Task.FromResult(true);
    }

    public Task<string> CreateCustomerAsync(string email, string name)
    {
        var customerId = $"mock_cus_{Guid.NewGuid():N}";
        _logger.LogInformation("Mock Customer Created - Email: {Email}, Name: {Name}, CustomerId: {CustomerId}",
            email, name, customerId);
        return Task.FromResult(customerId);
    }
}
