using FoodConnect.Shared.Models;
using FoodConnect.Shared.Validation;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace FoodConnect.Shared.DTOs;

public class RegisterRequest : IValidatableObject
{
    [Required(ErrorMessage = "Full name is required.")]
    [MinLength(2, ErrorMessage = "Name must be at least 2 characters.")]
    [MaxLength(120, ErrorMessage = "Name cannot exceed 120 characters.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email address is required.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [MaxLength(180, ErrorMessage = "Email cannot exceed 180 characters.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required.")]
    [MinLength(8, ErrorMessage = "Password must be at least 8 characters.")]
    [MaxLength(128, ErrorMessage = "Password cannot exceed 128 characters.")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Account role is required.")]
    public UserRole Role { get; set; }

    [MaxLength(160, ErrorMessage = "Restaurant name cannot exceed 160 characters.")]
    public string? RestaurantName { get; set; }

    [MaxLength(300, ErrorMessage = "Restaurant address cannot exceed 300 characters.")]
    public string? RestaurantAddress { get; set; }

    [MaxLength(30, ErrorMessage = "Contact number cannot exceed 30 characters.")]
    public string? RestaurantPhone { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Role != UserRole.Restaurant)
            yield break;

        if (string.IsNullOrWhiteSpace(RestaurantPhone))
        {
            yield return new ValidationResult("Contact number is required.", new[] { nameof(RestaurantPhone) });
            yield break;
        }

        if (!ContactPhoneValidator.IsValid(RestaurantPhone))
        {
            yield return new ValidationResult(
                $"Enter a valid phone number ({ContactPhoneValidator.MinDigits}–{ContactPhoneValidator.MaxDigits} digits).",
                new[] { nameof(RestaurantPhone) });
        }
    }
}

