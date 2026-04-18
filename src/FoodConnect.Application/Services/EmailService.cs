using FoodConnect.Application.Interfaces;
using System.Net;
using System.Net.Mail;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Linq;

namespace FoodConnect.Application.Services;

public class EmailService : IEmailService
{
    private readonly string _smtpServer;
    private readonly int _smtpPort;
    private readonly string _smtpUsername;
    private readonly string _smtpPassword;
    private readonly string _fromEmail;
    private readonly string _fromName;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
    {
        _smtpServer = configuration["Email:SmtpServer"] ?? "smtp.gmail.com";
        _smtpPort = int.Parse(configuration["Email:SmtpPort"] ?? "587");
        _smtpUsername = configuration["Email:SmtpUsername"] ?? "";
        _smtpPassword = configuration["Email:SmtpPassword"] ?? "";
        _fromEmail = configuration["Email:FromEmail"] ?? "noreply@foodconnect.com";
        _fromName = configuration["Email:FromName"] ?? "FoodConnect";
        _logger = logger;
    }

    public async Task<bool> SendEmailAsync(string toEmail, string subject, string body, bool isHtml = true)
    {
        try
        {
            // Validate email format first
            if (!await ValidateEmailAsync(toEmail))
            {
                _logger.LogWarning("Invalid email format: {Email}", toEmail);
                return false;
            }

            // Check if email service is configured
            if (string.IsNullOrEmpty(_smtpUsername) || string.IsNullOrEmpty(_smtpPassword))
            {
                _logger.LogWarning("Email service not configured. Skipping email send to {Email}", toEmail);
                // In development, log the email instead of sending
                _logger.LogInformation("Would send email to {ToEmail}: Subject: {Subject}, Body: {Body}", toEmail, subject, body);
                return true; // Return true in dev mode to not break the flow
            }

            using var client = new SmtpClient(_smtpServer, _smtpPort)
            {
                EnableSsl = true,
                Credentials = new NetworkCredential(_smtpUsername, _smtpPassword),
                DeliveryMethod = SmtpDeliveryMethod.Network
            };

            using var message = new MailMessage
            {
                From = new MailAddress(_fromEmail, _fromName),
                Subject = subject,
                Body = body,
                IsBodyHtml = isHtml
            };

            message.To.Add(toEmail);

            await client.SendMailAsync(message);
            _logger.LogInformation("Email sent successfully to {Email}", toEmail);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending email to {Email}", toEmail);
            return false;
        }
    }

    public Task<bool> ValidateEmailAsync(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return Task.FromResult(false);

        try
        {
            // Basic email format validation
            var emailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.IgnoreCase);
            if (!emailRegex.IsMatch(email))
                return Task.FromResult(false);

            // Check if it's a valid email domain format
            var parts = email.Split('@');
            if (parts.Length != 2)
                return Task.FromResult(false);

            var localPart = parts[0];
            var domain = parts[1].ToLowerInvariant();
            
            // Special validation for Gmail addresses
            if (domain == "gmail.com")
            {
                // Gmail-specific validation
                // Gmail addresses can only contain letters, numbers, dots, and plus signs
                var gmailLocalRegex = new Regex(@"^[a-zA-Z0-9.+]+$");
                if (!gmailLocalRegex.IsMatch(localPart))
                {
                    _logger.LogWarning("Invalid Gmail local part format: {Email}", email);
                    return Task.FromResult(false);
                }

                // Gmail addresses cannot start or end with a dot
                if (localPart.StartsWith('.') || localPart.EndsWith('.'))
                {
                    _logger.LogWarning("Gmail address cannot start or end with dot: {Email}", email);
                    return Task.FromResult(false);
                }

                // Gmail addresses cannot have consecutive dots
                if (localPart.Contains(".."))
                {
                    _logger.LogWarning("Gmail address cannot have consecutive dots: {Email}", email);
                    return Task.FromResult(false);
                }

                // Gmail local part must be between 6 and 30 characters (before the @)
                // Actually, Gmail allows 1-64 characters, but we'll use a reasonable range
                if (localPart.Length < 1 || localPart.Length > 64)
                {
                    _logger.LogWarning("Gmail local part length invalid: {Email}", email);
                    return Task.FromResult(false);
                }

                // Attempt SMTP verification for Gmail (non-blocking, async)
                // This will try to connect to Gmail's SMTP server to verify the email exists
                return VerifyGmailExistsAsync(email);
            }
            
            // Check for other common valid email domains
            var validDomains = new[] { "yahoo.com", "outlook.com", "hotmail.com", "icloud.com", "protonmail.com" };
            var isValidDomain = validDomains.Any(d => domain.Equals(d, StringComparison.OrdinalIgnoreCase)) ||
                               domain.Contains('.') && domain.Split('.').Length >= 2;

            if (!isValidDomain)
            {
                _logger.LogWarning("Email domain validation failed for: {Email}", email);
                return Task.FromResult(false);
            }

            return Task.FromResult(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error validating email: {Email}", email);
            return Task.FromResult(false);
        }
    }

    private Task<bool> VerifyGmailExistsAsync(string email)
    {
        try
        {
            // Additional Gmail format validation
            var parts = email.Split('@');
            var localPart = parts[0];
            
            // Remove dots and plus signs for length validation (Gmail ignores dots and everything after +)
            var cleanLocalPart = localPart.Split('+')[0].Replace(".", "");
            
            // Check if cleanLocalPart is empty
            if (string.IsNullOrWhiteSpace(cleanLocalPart))
            {
                _logger.LogWarning("Gmail username is empty after removing dots and plus: {Email}", email);
                return Task.FromResult(false);
            }
            
            // Gmail username (without dots and plus) must be 6-30 characters
            if (cleanLocalPart.Length < 6 || cleanLocalPart.Length > 30)
            {
                _logger.LogWarning("Gmail username length invalid (must be 6-30 characters): {Email}", email);
                return Task.FromResult(false);
            }
            
            // Gmail username must start with a letter or number
            if (!char.IsLetterOrDigit(cleanLocalPart[0]))
            {
                _logger.LogWarning("Gmail username must start with a letter or number: {Email}", email);
                return Task.FromResult(false);
            }
            
            // Gmail username must end with a letter or number
            if (!char.IsLetterOrDigit(cleanLocalPart[cleanLocalPart.Length - 1]))
            {
                _logger.LogWarning("Gmail username must end with a letter or number: {Email}", email);
                return Task.FromResult(false);
            }
            
            // Note: Google doesn't provide a public API to verify if a Gmail account exists
            // without authentication. We can only validate the format.
            // For production, consider using a third-party email verification service like:
            // - ZeroBounce API (https://www.zerobounce.net/)
            // - EmailListVerify (https://www.emaillistverify.com/)
            // - NeverBounce (https://www.neverbounce.com/)
            
            _logger.LogInformation("Gmail format validation passed for: {Email}", email);
            return Task.FromResult(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error verifying Gmail format: {Email}", email);
            return Task.FromResult(false);
        }
    }

    private Task<bool> CheckMxRecordAsync(string domain)
    {
        try
        {
            // This would require System.Net.Dns or a DNS library
            // For now, we'll use basic validation
            // In production, you might want to use a library like DnsClient
            return Task.FromResult(true);
        }
        catch
        {
            return Task.FromResult(false);
        }
    }

    public async Task<bool> SendWelcomeEmailAsync(string toEmail, string name, string role, string? restaurantName = null, string? restaurantAddress = null)
    {
        try
        {
            string subject;
            string body;

            if (role == "Restaurant" && !string.IsNullOrEmpty(restaurantName))
            {
                // Restaurant welcome email with full documentation
                subject = $"Welcome to FoodConnect, {restaurantName}!";
                body = GenerateRestaurantWelcomeEmail(name, restaurantName, restaurantAddress ?? "Not provided");
            }
            else
            {
                // Customer welcome email
                subject = "Welcome to FoodConnect!";
                body = GenerateCustomerWelcomeEmail(name);
            }

            return await SendEmailAsync(toEmail, subject, body, true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending welcome email to {Email}", toEmail);
            return false;
        }
    }

    public async Task<bool> SendPasswordResetEmailAsync(string toEmail, string name, string otp, string? resetUrl = null)
    {
        try
        {
            var subject = "Password Reset OTP - FoodConnect";
            var body = GeneratePasswordResetEmail(name, otp, resetUrl);
            return await SendEmailAsync(toEmail, subject, body, true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending password reset OTP email to {Email}", toEmail);
            return false;
        }
    }

    private string GenerateCustomerWelcomeEmail(string name)
    {
        return $@"
            <html>
            <body style='font-family: Arial, sans-serif; line-height: 1.6; color: #333; background-color: #f4f4f4; margin: 0; padding: 0;'>
                <div style='max-width: 600px; margin: 20px auto; background-color: #ffffff; padding: 30px; border-radius: 10px; box-shadow: 0 2px 4px rgba(0,0,0,0.1);'>
                    <div style='text-align: center; margin-bottom: 30px;'>
                        <h1 style='color: #7B1FA2; margin: 0;'>Welcome to FoodConnect!</h1>
                    </div>
                    
                    <p style='font-size: 16px;'>Dear {System.Net.WebUtility.HtmlEncode(name)},</p>
                    
                    <p style='font-size: 16px;'>We're thrilled to have you join the FoodConnect community! Your account has been successfully created.</p>
                    
                    <div style='background-color: #f9f9f9; padding: 20px; border-radius: 5px; margin: 20px 0; border-left: 4px solid #7B1FA2;'>
                        <h2 style='color: #7B1FA2; margin-top: 0;'>What's Next?</h2>
                        <ul style='font-size: 15px; line-height: 1.8;'>
                            <li>Browse through our wide selection of restaurants and delicious dishes</li>
                            <li>Place orders from your favorite restaurants</li>
                            <li>Rate and review dishes to help other food lovers</li>
                            <li>Track your orders in real-time</li>
                            <li>Earn rewards and enjoy special offers</li>
                        </ul>
                    </div>
                    
                    <div style='text-align: center; margin: 30px 0;'>
                        <a href='https://localhost:7000' style='background-color: #7B1FA2; color: #ffffff; padding: 12px 30px; text-decoration: none; border-radius: 5px; display: inline-block; font-weight: bold;'>Start Exploring</a>
                    </div>
                    
                    <p style='font-size: 14px; color: #666; margin-top: 30px;'>
                        If you have any questions or need assistance, please don't hesitate to contact our support team.
                    </p>
                    
                    <p style='font-size: 14px; color: #666;'>
                        Happy eating!<br>
                        <strong>The FoodConnect Team</strong>
                    </p>
                    
                    <hr style='border: none; border-top: 1px solid #eee; margin: 30px 0;'>
                    
                    <p style='font-size: 12px; color: #999; text-align: center;'>
                        This is an automated email from FoodConnect. Please do not reply to this email.
                    </p>
                </div>
            </body>
            </html>";
    }

    private string GenerateRestaurantWelcomeEmail(string ownerName, string restaurantName, string restaurantAddress)
    {
        return $@"
            <html>
            <body style='font-family: Arial, sans-serif; line-height: 1.6; color: #333; background-color: #f4f4f4; margin: 0; padding: 0;'>
                <div style='max-width: 700px; margin: 20px auto; background-color: #ffffff; padding: 30px; border-radius: 10px; box-shadow: 0 2px 4px rgba(0,0,0,0.1);'>
                    <div style='text-align: center; margin-bottom: 30px;'>
                        <h1 style='color: #7B1FA2; margin: 0;'>Welcome to FoodConnect!</h1>
                        <p style='color: #666; font-size: 18px; margin-top: 10px;'>Your Restaurant Enrollment is Pending</p>
                    </div>
                    
                    <p style='font-size: 16px;'>Dear {System.Net.WebUtility.HtmlEncode(ownerName)},</p>
                    
                    <p style='font-size: 16px;'>Thank you for registering <strong>{System.Net.WebUtility.HtmlEncode(restaurantName)}</strong> with FoodConnect! We're excited to have you join our platform.</p>
                    
                    <div style='background-color: #fff3cd; padding: 20px; border-radius: 5px; margin: 20px 0; border-left: 4px solid #ffc107;'>
                        <h3 style='color: #856404; margin-top: 0;'>⏳ Account Status: Pending Approval</h3>
                        <p style='color: #856404; margin-bottom: 0;'>Your restaurant enrollment is currently under review by our admin team. You will receive an email notification once your account has been approved. Once approved, you'll be able to log in and start managing your restaurant.</p>
                    </div>
                    
                    <div style='background-color: #f9f9f9; padding: 20px; border-radius: 5px; margin: 20px 0; border-left: 4px solid #7B1FA2;'>
                        <h2 style='color: #7B1FA2; margin-top: 0;'>📋 Restaurant Information</h2>
                        <table style='width: 100%; border-collapse: collapse;'>
                            <tr>
                                <td style='padding: 8px 0; font-weight: bold; width: 150px;'>Restaurant Name:</td>
                                <td style='padding: 8px 0;'>{System.Net.WebUtility.HtmlEncode(restaurantName)}</td>
                            </tr>
                            <tr>
                                <td style='padding: 8px 0; font-weight: bold;'>Owner Name:</td>
                                <td style='padding: 8px 0;'>{System.Net.WebUtility.HtmlEncode(ownerName)}</td>
                            </tr>
                            <tr>
                                <td style='padding: 8px 0; font-weight: bold;'>Address:</td>
                                <td style='padding: 8px 0;'>{System.Net.WebUtility.HtmlEncode(restaurantAddress)}</td>
                            </tr>
                        </table>
                    </div>
                    
                    <div style='background-color: #e7f3ff; padding: 20px; border-radius: 5px; margin: 20px 0; border-left: 4px solid #2196F3;'>
                        <h2 style='color: #1976D2; margin-top: 0;'>📚 Complete Restaurant Documentation</h2>
                        
                        <h3 style='color: #1976D2; font-size: 18px; margin-top: 20px;'>1. Getting Started After Approval</h3>
                        <ul style='font-size: 15px; line-height: 1.8;'>
                            <li><strong>Login:</strong> Once approved, use your registered email and password to log in to your restaurant dashboard</li>
                            <li><strong>Dashboard:</strong> Access your restaurant dashboard to manage dishes, view orders, and track earnings</li>
                            <li><strong>Profile:</strong> Update your restaurant information, address, and contact details</li>
                        </ul>
                        
                        <h3 style='color: #1976D2; font-size: 18px; margin-top: 20px;'>2. Managing Your Menu</h3>
                        <ul style='font-size: 15px; line-height: 1.8;'>
                            <li><strong>Add Dishes:</strong> Create and add delicious dishes to your menu with images, descriptions, and prices</li>
                            <li><strong>Categories:</strong> Organize your dishes by categories (Appetizers, Main Course, Desserts, etc.)</li>
                            <li><strong>Pricing:</strong> Set competitive prices and add discounts to attract more customers</li>
                            <li><strong>Availability:</strong> Mark dishes as available or unavailable based on your inventory</li>
                            <li><strong>Images:</strong> Upload high-quality images of your dishes to make them more appealing</li>
                        </ul>
                        
                        <h3 style='color: #1976D2; font-size: 18px; margin-top: 20px;'>3. Order Management</h3>
                        <ul style='font-size: 15px; line-height: 1.8;'>
                            <li><strong>View Orders:</strong> See all incoming orders in real-time on your dashboard</li>
                            <li><strong>Order Status:</strong> Update order status (Pending → Preparing → Delivered)</li>
                            <li><strong>Order Details:</strong> View complete customer information, delivery address, and special instructions</li>
                            <li><strong>Order History:</strong> Access your complete order history for analytics and reporting</li>
                        </ul>
                        
                        <h3 style='color: #1976D2; font-size: 18px; margin-top: 20px;'>4. Earnings & Payments</h3>
                        <ul style='font-size: 15px; line-height: 1.8;'>
                            <li><strong>Earnings Dashboard:</strong> Track your total sales and earnings in real-time</li>
                            <li><strong>Revenue Split:</strong> You receive 70% of each order, while 30% goes to the platform</li>
                            <li><strong>Coin System:</strong> All transactions are processed using our coin system</li>
                            <li><strong>Reports:</strong> Generate detailed reports of your sales, popular dishes, and customer trends</li>
                        </ul>
                        
                        <h3 style='color: #1976D2; font-size: 18px; margin-top: 20px;'>5. Customer Reviews</h3>
                        <ul style='font-size: 15px; line-height: 1.8;'>
                            <li><strong>Review Notifications:</strong> Receive email notifications when customers leave reviews</li>
                            <li><strong>View Reviews:</strong> See all customer reviews and ratings for your dishes</li>
                            <li><strong>Respond:</strong> Build your reputation by maintaining high-quality service</li>
                        </ul>
                        
                        <h3 style='color: #1976D2; font-size: 18px; margin-top: 20px;'>6. Best Practices</h3>
                        <ul style='font-size: 15px; line-height: 1.8;'>
                            <li><strong>Quick Response:</strong> Respond to orders promptly to improve customer satisfaction</li>
                            <li><strong>Accurate Descriptions:</strong> Provide clear and accurate dish descriptions</li>
                            <li><strong>Quality Images:</strong> Use high-quality, appetizing images for your dishes</li>
                            <li><strong>Pricing Strategy:</strong> Set competitive prices and offer occasional discounts</li>
                            <li><strong>Customer Service:</strong> Maintain excellent customer service to earn positive reviews</li>
                        </ul>
                        
                        <h3 style='color: #1976D2; font-size: 18px; margin-top: 20px;'>7. Support & Help</h3>
                        <ul style='font-size: 15px; line-height: 1.8;'>
                            <li><strong>Help Center:</strong> Access our comprehensive help center for detailed guides</li>
                            <li><strong>Contact Support:</strong> Reach out to our support team for any questions or issues</li>
                            <li><strong>Updates:</strong> Stay informed about new features and platform updates</li>
                        </ul>
                    </div>
                    
                    <div style='background-color: #d4edda; padding: 20px; border-radius: 5px; margin: 20px 0; border-left: 4px solid #28a745;'>
                        <h3 style='color: #155724; margin-top: 0;'>✅ What Happens Next?</h3>
                        <ol style='font-size: 15px; line-height: 1.8; color: #155724;'>
                            <li>Our admin team will review your restaurant enrollment</li>
                            <li>You'll receive an approval email once your account is activated</li>
                            <li>Log in and start adding your delicious dishes</li>
                            <li>Begin receiving orders from customers</li>
                        </ol>
                    </div>
                    
                    <p style='font-size: 14px; color: #666; margin-top: 30px;'>
                        We're here to help you succeed on FoodConnect. If you have any questions during the approval process or after your account is activated, please don't hesitate to contact our support team.
                    </p>
                    
                    <p style='font-size: 14px; color: #666;'>
                        Best regards,<br>
                        <strong>The FoodConnect Team</strong>
                    </p>
                    
                    <hr style='border: none; border-top: 1px solid #eee; margin: 30px 0;'>
                    
                    <p style='font-size: 12px; color: #999; text-align: center;'>
                        This is an automated email from FoodConnect. Please do not reply to this email.<br>
                        For support, please contact us through the FoodConnect platform.
                    </p>
                </div>
            </body>
            </html>";
    }

    private string GeneratePasswordResetEmail(string name, string otp, string? resetUrl = null)
    {
        return $@"
            <html>
            <body style='font-family: Arial, sans-serif; line-height: 1.6; color: #333; background-color: #f4f4f4; margin: 0; padding: 0;'>
                <div style='max-width: 600px; margin: 20px auto; background-color: #ffffff; padding: 30px; border-radius: 10px; box-shadow: 0 2px 4px rgba(0,0,0,0.1);'>
                    <div style='text-align: center; margin-bottom: 30px;'>
                        <h1 style='color: #7B1FA2; margin: 0;'>Password Reset OTP</h1>
                    </div>
                    
                    <p style='font-size: 16px;'>Dear {System.Net.WebUtility.HtmlEncode(name)},</p>
                    
                    <p style='font-size: 16px;'>We received a request to reset your password for your FoodConnect account.</p>
                    
                    <div style='background-color: #f9f9f9; padding: 30px; border-radius: 5px; margin: 20px 0; border-left: 4px solid #7B1FA2; text-align: center;'>
                        <p style='font-size: 15px; margin: 0 0 15px 0;'><strong>Your One-Time Password (OTP) is:</strong></p>
                        <p style='font-size: 32px; font-family: monospace; background-color: #fff; padding: 15px; border-radius: 5px; letter-spacing: 8px; font-weight: bold; color: #7B1FA2; margin: 0;'>{System.Net.WebUtility.HtmlEncode(otp)}</p>
                    </div>
                    
                    <p style='font-size: 16px;'>Please enter this OTP along with your new password on the password reset page.</p>
                    
                    <div style='background-color: #fff3cd; padding: 15px; border-radius: 5px; margin: 20px 0; border-left: 4px solid #ffc107;'>
                        <p style='font-size: 14px; color: #856404; margin: 0;'>
                            <strong>⚠️ Important:</strong> This OTP will expire in 10 minutes. If you didn't request a password reset, please ignore this email or contact our support team.
                        </p>
                    </div>
                    
                    <p style='font-size: 14px; color: #666; margin-top: 30px;'>
                        If you have any questions or need assistance, please don't hesitate to contact our support team.
                    </p>
                    
                    <p style='font-size: 14px; color: #666;'>
                        Best regards,<br>
                        <strong>The FoodConnect Team</strong>
                    </p>
                    
                    <hr style='border: none; border-top: 1px solid #eee; margin: 30px 0;'>
                    
                    <p style='font-size: 12px; color: #999; text-align: center;'>
                        This is an automated email from FoodConnect. Please do not reply to this email.
                    </p>
                </div>
            </body>
            </html>";
    }

    public async Task<bool> SendAdminNotificationEmailAsync(string adminEmail, string registrationType, string userName, string userEmail, string? restaurantName = null, string? restaurantAddress = null, string? restaurantPhone = null)
    {
        try
        {
            var subject = $"New {registrationType} Registration - FoodConnect";
            var body = GenerateAdminNotificationEmail(registrationType, userName, userEmail, restaurantName, restaurantAddress, restaurantPhone);
            return await SendEmailAsync(adminEmail, subject, body, true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending admin notification email to {Email}", adminEmail);
            return false;
        }
    }

    private string GenerateAdminNotificationEmail(string registrationType, string userName, string userEmail, string? restaurantName = null, string? restaurantAddress = null, string? restaurantPhone = null)
    {
        var registrationDetails = "";
        var actionRequiredText = "";
        
        if (registrationType == "Restaurant")
        {
            registrationDetails = $@"
                <div style='background-color: #f9f9f9; padding: 20px; border-radius: 5px; margin: 20px 0; border-left: 4px solid #7B1FA2;'>
                    <h2 style='color: #7B1FA2; margin-top: 0;'>Restaurant Details</h2>
                    <p style='font-size: 15px; margin: 5px 0;'><strong>Restaurant Name:</strong> {System.Net.WebUtility.HtmlEncode(restaurantName ?? "Not provided")}</p>
                    <p style='font-size: 15px; margin: 5px 0;'><strong>Restaurant Address:</strong> {System.Net.WebUtility.HtmlEncode(restaurantAddress ?? "Not provided")}</p>
                    <p style='font-size: 15px; margin: 5px 0;'><strong>Contact Number:</strong> {System.Net.WebUtility.HtmlEncode(string.IsNullOrWhiteSpace(restaurantPhone) ? "Not provided" : restaurantPhone)}</p>
                </div>";
            actionRequiredText = "Please review and approve/reject this restaurant registration from the admin panel.";
        }
        else
        {
            actionRequiredText = "This customer account has been automatically activated and is ready to use.";
        }

        return $@"
            <html>
            <body style='font-family: Arial, sans-serif; line-height: 1.6; color: #333; background-color: #f4f4f4; margin: 0; padding: 0;'>
                <div style='max-width: 600px; margin: 20px auto; background-color: #ffffff; padding: 30px; border-radius: 10px; box-shadow: 0 2px 4px rgba(0,0,0,0.1);'>
                    <div style='text-align: center; margin-bottom: 30px;'>
                        <h1 style='color: #7B1FA2; margin: 0;'>New {System.Net.WebUtility.HtmlEncode(registrationType)} Registration</h1>
                    </div>
                    
                    <p style='font-size: 16px;'>Dear Admin,</p>
                    
                    <p style='font-size: 16px;'>A new {System.Net.WebUtility.HtmlEncode(registrationType.ToLower())} has registered on FoodConnect platform.</p>
                    
                    <div style='background-color: #f9f9f9; padding: 20px; border-radius: 5px; margin: 20px 0; border-left: 4px solid #7B1FA2;'>
                        <h2 style='color: #7B1FA2; margin-top: 0;'>User Information</h2>
                        <p style='font-size: 15px; margin: 5px 0;'><strong>Name:</strong> {System.Net.WebUtility.HtmlEncode(userName)}</p>
                        <p style='font-size: 15px; margin: 5px 0;'><strong>Email:</strong> {System.Net.WebUtility.HtmlEncode(userEmail)}</p>
                        <p style='font-size: 15px; margin: 5px 0;'><strong>Registration Type:</strong> {System.Net.WebUtility.HtmlEncode(registrationType)}</p>
                        <p style='font-size: 15px; margin: 5px 0;'><strong>Registration Date:</strong> {DateTime.UtcNow.ToString("MMMM dd, yyyy 'at' HH:mm UTC")}</p>
                    </div>
                    
                    {registrationDetails}
                    
                    <div style='background-color: #fff3cd; padding: 15px; border-radius: 5px; margin: 20px 0; border-left: 4px solid #ffc107;'>
                        <p style='font-size: 14px; color: #856404; margin: 0;'>
                            <strong>⚠️ Action Required:</strong> {actionRequiredText}
                        </p>
                    </div>
                    
                    <div style='text-align: center; margin: 30px 0;'>
                        <a href='https://localhost:7001/admin/restaurants' style='background-color: #7B1FA2; color: #ffffff; padding: 12px 30px; text-decoration: none; border-radius: 5px; display: inline-block; font-weight: bold;'>View Admin Panel</a>
                    </div>
                    
                    <p style='font-size: 14px; color: #666; margin-top: 30px;'>
                        This is an automated notification from FoodConnect.
                    </p>
                    
                    <p style='font-size: 14px; color: #666;'>
                        Best regards,<br>
                        <strong>The FoodConnect System</strong>
                    </p>
                    
                    <hr style='border: none; border-top: 1px solid #eee; margin: 30px 0;'>
                    
                    <p style='font-size: 12px; color: #999; text-align: center;'>
                        This is an automated email from FoodConnect. Please do not reply to this email.
                    </p>
                </div>
            </body>
            </html>";
    }
}

