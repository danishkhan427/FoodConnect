using System.ComponentModel.DataAnnotations;

namespace FoodConnect.Shared.DTOs;

public class LoginRequest
{
    [Required(ErrorMessage = "Email address is required.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required.")]
    [MinLength(6, ErrorMessage = "Password must be at least 6 characters.")]
    [MaxLength(128, ErrorMessage = "Password is too long.")]
    public string Password { get; set; } = string.Empty;
}

