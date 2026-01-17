namespace SaaSStarterKit.Core.Interfaces;

public interface IPaymentService
{
    Task<PaymentResult> ProcessPaymentAsync(string customerId, decimal amount, string description);
    Task<PaymentResult> CreateSubscriptionAsync(string customerId, string planId);
    Task<bool> CancelSubscriptionAsync(string subscriptionId);
    Task<string> CreateCustomerAsync(string email, string name);
}

public class PaymentResult
{
    public bool Success { get; set; }
    public string? PaymentId { get; set; }
    public string? ErrorMessage { get; set; }
}
