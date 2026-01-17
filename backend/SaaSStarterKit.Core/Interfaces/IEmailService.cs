namespace SaaSStarterKit.Core.Interfaces;

public interface IEmailService
{
    Task SendWelcomeEmailAsync(string toEmail, string userName);
    Task SendPasswordResetEmailAsync(string toEmail, string resetToken);
    Task SendSubscriptionConfirmationAsync(string toEmail, string userName, string planName);
    Task SendSubscriptionCancelledAsync(string toEmail, string userName);
    Task SendPaymentReceiptAsync(string toEmail, string userName, decimal amount, string planName);
}
