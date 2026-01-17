using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;
using MailKit.Net.Smtp;
using SaaSStarterKit.Core.Interfaces;
using SaaSStarterKit.Infrastructure.Configuration;

namespace SaaSStarterKit.Infrastructure.Services;

public class EmailService : IEmailService
{
    private readonly EmailSettings _emailSettings;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IOptions<EmailSettings> emailSettings, ILogger<EmailService> logger)
    {
        _emailSettings = emailSettings.Value;
        _logger = logger;
    }

    public async Task SendWelcomeEmailAsync(string toEmail, string userName)
    {
        var subject = "Welcome to SaaS Starter Kit!";
        var body = $@"
            <h1>Welcome, {userName}!</h1>
            <p>Thank you for signing up for SaaS Starter Kit.</p>
            <p>You can now log in and start exploring all the features available to you.</p>
            <p>If you have any questions, feel free to reach out to our support team.</p>
            <p>Best regards,<br/>The SaaS Starter Kit Team</p>
        ";

        await SendEmailAsync(toEmail, subject, body);
    }

    public async Task SendPasswordResetEmailAsync(string toEmail, string resetToken)
    {
        var subject = "Password Reset Request";
        var resetLink = $"https://yourapp.com/reset-password?token={resetToken}";
        var body = $@"
            <h1>Password Reset Request</h1>
            <p>You have requested to reset your password.</p>
            <p>Click the link below to reset your password:</p>
            <p><a href='{resetLink}'>Reset Password</a></p>
            <p>If you did not request this, please ignore this email.</p>
            <p>This link will expire in 1 hour.</p>
        ";

        await SendEmailAsync(toEmail, subject, body);
    }

    public async Task SendSubscriptionConfirmationAsync(string toEmail, string userName, string planName)
    {
        var subject = "Subscription Confirmed";
        var body = $@"
            <h1>Subscription Confirmed!</h1>
            <p>Hi {userName},</p>
            <p>Your subscription to the <strong>{planName}</strong> plan has been confirmed.</p>
            <p>You now have access to all the features included in your plan.</p>
            <p>Thank you for choosing SaaS Starter Kit!</p>
        ";

        await SendEmailAsync(toEmail, subject, body);
    }

    public async Task SendSubscriptionCancelledAsync(string toEmail, string userName)
    {
        var subject = "Subscription Cancelled";
        var body = $@"
            <h1>Subscription Cancelled</h1>
            <p>Hi {userName},</p>
            <p>Your subscription has been cancelled as requested.</p>
            <p>You will continue to have access until the end of your current billing period.</p>
            <p>We're sorry to see you go. If you change your mind, you can resubscribe at any time.</p>
        ";

        await SendEmailAsync(toEmail, subject, body);
    }

    public async Task SendPaymentReceiptAsync(string toEmail, string userName, decimal amount, string planName)
    {
        var subject = "Payment Receipt";
        var body = $@"
            <h1>Payment Receipt</h1>
            <p>Hi {userName},</p>
            <p>This is a receipt for your recent payment:</p>
            <table style='border-collapse: collapse;'>
                <tr>
                    <td style='padding: 8px; border: 1px solid #ddd;'>Plan</td>
                    <td style='padding: 8px; border: 1px solid #ddd;'>{planName}</td>
                </tr>
                <tr>
                    <td style='padding: 8px; border: 1px solid #ddd;'>Amount</td>
                    <td style='padding: 8px; border: 1px solid #ddd;'>${amount:F2}</td>
                </tr>
                <tr>
                    <td style='padding: 8px; border: 1px solid #ddd;'>Date</td>
                    <td style='padding: 8px; border: 1px solid #ddd;'>{DateTime.UtcNow:MMMM dd, yyyy}</td>
                </tr>
            </table>
            <p>Thank you for your payment!</p>
        ";

        await SendEmailAsync(toEmail, subject, body);
    }

    private async Task SendEmailAsync(string toEmail, string subject, string htmlBody)
    {
        if (_emailSettings.UseMock)
        {
            _logger.LogInformation("Mock Email - To: {ToEmail}, Subject: {Subject}", toEmail, subject);
            _logger.LogDebug("Mock Email Body: {Body}", htmlBody);
            return;
        }

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(_emailSettings.FromName, _emailSettings.FromEmail));
        message.To.Add(MailboxAddress.Parse(toEmail));
        message.Subject = subject;

        var builder = new BodyBuilder { HtmlBody = htmlBody };
        message.Body = builder.ToMessageBody();

        using var client = new SmtpClient();
        await client.ConnectAsync(_emailSettings.SmtpHost, _emailSettings.SmtpPort, MailKit.Security.SecureSocketOptions.StartTls);
        await client.AuthenticateAsync(_emailSettings.SmtpUsername, _emailSettings.SmtpPassword);
        await client.SendAsync(message);
        await client.DisconnectAsync(true);

        _logger.LogInformation("Email sent to {ToEmail} with subject: {Subject}", toEmail, subject);
    }
}
