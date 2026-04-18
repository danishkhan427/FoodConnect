using FoodConnect.Application.Interfaces;
using FoodConnect.Application.Interfaces.Repositories;
using FoodConnect.Domain.Entities;
using FoodConnect.Shared.Constants;
using FoodConnect.Shared.DTOs;
using FoodConnect.Shared.Models;
using FoodConnect.Shared.Validation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BCrypt.Net;

namespace FoodConnect.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IRestaurantRepository _restaurantRepository;
    private readonly ICoinRepository _coinRepository;
    private readonly INotificationService _notificationService;
    private readonly IConfiguration _configuration;
    private readonly IEmailService _emailService;
    private readonly ILogger<AuthService>? _logger;

    public AuthService(
        IUserRepository userRepository,
        IRestaurantRepository restaurantRepository,
        ICoinRepository coinRepository,
        INotificationService notificationService,
        IConfiguration configuration,
        IEmailService emailService,
        ILogger<AuthService>? logger = null)
    {
        _userRepository = userRepository;
        _restaurantRepository = restaurantRepository;
        _coinRepository = coinRepository;
        _notificationService = notificationService;
        _configuration = configuration;
        _emailService = emailService;
        _logger = logger;
    }

    public async Task<LoginResponse?> LoginAsync(LoginRequest request)
    {
        var user = await _userRepository.GetByEmailAsync(request.Email);
        if (user == null)
            return null;

        if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            return null;

        // Check if restaurant is approved BEFORE generating token
        if (user.Role == UserRole.Restaurant)
        {
            var restaurant = await _restaurantRepository.GetByUserIdAsync(user.Id);
            if (restaurant == null)
                return null; // Restaurant not found
            
            // If restaurant is not approved, return null to block login
            if (restaurant.Status != RestaurantStatus.Approved)
            {
                return null; // This will trigger the controller to check status and return appropriate message
            }
        }

        var token = GenerateJwtToken(user);

        return new LoginResponse
        {
            Token = token,
            Email = user.Email,
            Name = user.Name,
            Role = user.Role.ToString(),
            UserId = user.Id
        };
    }

    public async Task<ApiResponse<LoginResponse>> RegisterAsync(RegisterRequest request)
    {
        var response = new ApiResponse<LoginResponse>();

        // Validate email format and existence
        if (string.IsNullOrEmpty(request.Email) || !request.Email.Contains("@"))
        {
            response.Success = false;
            response.Message = "Invalid email format";
            return response;
        }

        // Special validation for customer registration - verify Gmail if it's a Gmail address
        var emailLower = request.Email.ToLowerInvariant();
        if (request.Role == UserRole.Customer && emailLower.EndsWith("@gmail.com"))
        {
            if (!await _emailService.ValidateEmailAsync(request.Email))
            {
                response.Success = false;
                response.Message = "Invalid Gmail address. Please enter a valid Gmail account. Make sure the email format is correct (e.g., username@gmail.com).";
                return response;
            }
        }
        else
        {
            // For non-Gmail or non-customer registrations, do basic validation
            if (!await _emailService.ValidateEmailAsync(request.Email))
            {
                response.Success = false;
                response.Message = "Invalid email address. Please use a valid email address (e.g., Gmail, Yahoo, Outlook, or other valid email providers).";
                return response;
            }
        }

        // Check if email already exists in our database
        var existingUser = await _userRepository.GetByEmailAsync(request.Email);
        if (existingUser != null)
        {
            response.Success = false;
            response.Message = "Email already exists";
            response.Errors.Add("Email already registered");
            return response;
        }

        if (request.Role == UserRole.Restaurant)
        {
            if (string.IsNullOrWhiteSpace(request.RestaurantName))
            {
                response.Success = false;
                response.Message = "Restaurant name is required";
                return response;
            }

            if (string.IsNullOrWhiteSpace(request.RestaurantAddress))
            {
                response.Success = false;
                response.Message = "Restaurant address is required";
                return response;
            }

            if (!ContactPhoneValidator.IsValid(request.RestaurantPhone))
            {
                response.Success = false;
                response.Message = $"Contact number must contain between {ContactPhoneValidator.MinDigits} and {ContactPhoneValidator.MaxDigits} digits.";
                return response;
            }
        }

        try
        {
        // Create user
        var user = new User
        {
            Name = request.Name,
            Email = request.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Role = request.Role,
            CreatedAt = DateTime.UtcNow
        };

        user = await _userRepository.AddAsync(user);

        // Create coin account for user
        var coin = new Coin
        {
            UserId = user.Id,
            Balance = 0,
            UpdatedAt = DateTime.UtcNow
        };
        await _coinRepository.AddAsync(coin);

        // If restaurant, create restaurant request
        if (request.Role == UserRole.Restaurant)
        {
            var restaurant = new Restaurant
            {
                UserId = user.Id,
                Name = request.RestaurantName!,
                Email = request.Email,
                Address = request.RestaurantAddress ?? string.Empty,
                Phone = ContactPhoneValidator.Normalize(request.RestaurantPhone!),
                Status = RestaurantStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };
            await _restaurantRepository.AddAsync(restaurant);
            
            // Notify admin
            var adminUsers = await _userRepository.FindAsync(u => u.Role == UserRole.Admin);
            foreach (var admin in adminUsers)
            {
                await _notificationService.CreateNotificationAsync(
                    admin.Id,
                    "New Restaurant Enrollment",
                    $"Restaurant '{request.RestaurantName}' has requested to join the platform."
                );
                
                // Send email notification to admin
                _ = Task.Run(async () =>
                {
                    try
                    {
                        await _emailService.SendAdminNotificationEmailAsync(
                            admin.Email,
                            "Restaurant",
                            user.Name,
                            user.Email,
                            request.RestaurantName,
                            request.RestaurantAddress,
                            ContactPhoneValidator.Normalize(request.RestaurantPhone!)
                        );
                    }
                    catch (Exception ex)
                    {
                        _logger?.LogError(ex, "Error sending admin notification email for restaurant registration");
                    }
                });
            }
            
            // Send welcome email to restaurant owner
            _ = Task.Run(async () =>
            {
                try
                {
                    await _emailService.SendWelcomeEmailAsync(
                        user.Email,
                        user.Name,
                        "Restaurant",
                        request.RestaurantName,
                        request.RestaurantAddress
                    );
                }
                catch (Exception ex)
                {
                    // Log error but don't fail registration
                    Console.WriteLine($"Error sending welcome email: {ex.Message}");
                }
            });
            
            // Restaurant registration successful but needs approval - don't return token
            response.Success = true;
            response.Message = "Registration successful! Your restaurant enrollment is pending admin approval. You will be able to login once approved.";
            response.Data = null; // No token for pending restaurants
            return response;
        }

        // For customers, generate token and allow immediate login
        var token = GenerateJwtToken(user);

        // Notify admin about new customer registration
        var customerAdminUsers = await _userRepository.FindAsync(u => u.Role == UserRole.Admin);
        foreach (var admin in customerAdminUsers)
        {
            // Send email notification to admin
            _ = Task.Run(async () =>
            {
                try
                {
                    await _emailService.SendAdminNotificationEmailAsync(
                        admin.Email,
                        "Customer",
                        user.Name,
                        user.Email
                    );
                }
                catch (Exception ex)
                {
                    _logger?.LogError(ex, "Error sending admin notification email for customer registration");
                }
            });
        }

        // Send welcome email to customer
        _ = Task.Run(async () =>
        {
            try
            {
                await _emailService.SendWelcomeEmailAsync(
                    user.Email,
                    user.Name,
                    "Customer",
                    null,
                    null
                );
            }
            catch (Exception ex)
            {
                // Log error but don't fail registration
                Console.WriteLine($"Error sending welcome email: {ex.Message}");
            }
        });

        response.Success = true;
        response.Message = "Registration successful";
        response.Data = new LoginResponse
        {
            Token = token,
            Email = user.Email,
            Name = user.Name,
            Role = user.Role.ToString(),
            UserId = user.Id
        };

        return response;
        }
        catch (DbUpdateException ex)
        {
            _logger?.LogError(ex, "Registration failed while saving to the database.");
            response.Success = false;
            response.Message = "Registration could not be saved. Your database is missing the latest tables/columns. Stop the API, run SQL script add_restaurant_phone.sql on your FoodConnect database (or restart the API so migrations apply), then try again.";
            var detail = ex.InnerException?.Message ?? ex.Message;
            if (!string.IsNullOrEmpty(detail))
                response.Errors.Add(detail);
            return response;
        }
    }

    public Task<bool> ValidateTokenAsync(string token)
    {
        try
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var jwtKey = _configuration["Jwt:Key"];
            if (string.IsNullOrWhiteSpace(jwtKey))
            {
                return Task.FromResult(false);
            }

            var key = Encoding.UTF8.GetBytes(jwtKey);
            tokenHandler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = false,
                ValidateAudience = false,
                ClockSkew = TimeSpan.Zero
            }, out SecurityToken validatedToken);
            return Task.FromResult(true);
        }
        catch
        {
            return Task.FromResult(false);
        }
    }

    private string GenerateJwtToken(User user)
    {
        var jwtKey = _configuration["Jwt:Key"];
        if (string.IsNullOrWhiteSpace(jwtKey))
        {
            throw new InvalidOperationException("JWT key is missing. Configure 'Jwt:Key' before generating tokens.");
        }

        var key = Encoding.UTF8.GetBytes(jwtKey);
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Role, user.Role.ToString())
            }),
            Expires = DateTime.UtcNow.AddDays(7),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }

    public async Task<ApiResponse<string>> ForgotPasswordAsync(string email)
    {
        var response = new ApiResponse<string>();

        if (string.IsNullOrWhiteSpace(email))
        {
            response.Success = false;
            response.Message = "Email is required";
            return response;
        }

        var user = await _userRepository.GetByEmailAsync(email);
        if (user == null)
        {
            // Don't reveal if email exists for security
            response.Success = true;
            response.Message = "If the email exists, an OTP has been sent to your email.";
            response.Data = null;
            return response;
        }

        // Generate 6-digit OTP
        var random = new Random();
        var otp = random.Next(100000, 999999).ToString(); // 6-digit OTP
        user.PasswordResetToken = otp; // Store OTP in PasswordResetToken field
        user.PasswordResetTokenExpiry = DateTime.UtcNow.AddMinutes(10); // OTP expires in 10 minutes
        await _userRepository.UpdateAsync(user);

        // Send OTP email
        try
        {
            await _emailService.SendPasswordResetEmailAsync(user.Email, user.Name, otp);
            response.Success = true;
            response.Message = "OTP has been sent to your email. Please check your inbox.";
            response.Data = null; // Don't return OTP for security
        }
        catch (Exception ex)
        {
            response.Success = false;
            response.Message = "Error sending OTP email. Please try again later.";
            _logger?.LogError(ex, "Error sending OTP email to {Email}", email);
        }

        return response;
    }

    public async Task<ApiResponse<bool>> ResetPasswordAsync(string email, string otp, string newPassword)
    {
        var response = new ApiResponse<bool>();

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(otp) || string.IsNullOrWhiteSpace(newPassword))
        {
            response.Success = false;
            response.Message = "Email, OTP, and new password are required";
            return response;
        }

        if (newPassword.Length < 6)
        {
            response.Success = false;
            response.Message = "Password must be at least 6 characters long";
            return response;
        }

        var user = await _userRepository.GetByEmailAsync(email);
        if (user == null)
        {
            response.Success = false;
            response.Message = "Invalid email or OTP";
            return response;
        }

        // Validate OTP
        if (string.IsNullOrEmpty(user.PasswordResetToken) || user.PasswordResetToken != otp)
        {
            response.Success = false;
            response.Message = "Invalid OTP";
            return response;
        }

        // Check if OTP has expired
        if (user.PasswordResetTokenExpiry == null || user.PasswordResetTokenExpiry < DateTime.UtcNow)
        {
            response.Success = false;
            response.Message = "OTP has expired. Please request a new OTP.";
            return response;
        }

        // Update password
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
        user.PasswordResetToken = null;
        user.PasswordResetTokenExpiry = null;
        user.UpdatedAt = DateTime.UtcNow;
        await _userRepository.UpdateAsync(user);

        response.Success = true;
        response.Message = "Password has been reset successfully";
        response.Data = true;

        return response;
    }
}

