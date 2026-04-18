namespace FoodConnect.Application.Interfaces;

public interface IEmailService
{
    Task<bool> SendEmailAsync(string toEmail, string subject, string body, bool isHtml = true);
    Task<bool> ValidateEmailAsync(string email);
    Task<bool> SendWelcomeEmailAsync(string toEmail, string name, string role, string? restaurantName = null, string? restaurantAddress = null);
    Task<bool> SendPasswordResetEmailAsync(string toEmail, string name, string otp, string? resetUrl = null);
    Task<bool> SendAdminNotificationEmailAsync(string adminEmail, string registrationType, string userName, string userEmail, string? restaurantName = null, string? restaurantAddress = null, string? restaurantPhone = null);
}

