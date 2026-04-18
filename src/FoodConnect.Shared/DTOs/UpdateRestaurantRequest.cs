using System.ComponentModel.DataAnnotations;

namespace FoodConnect.Shared.DTOs;

public class UpdateRestaurantRequest
{
    [Required(ErrorMessage = "Restaurant name is required.")]
    [MinLength(2, ErrorMessage = "Restaurant name must be at least 2 characters.")]
    [MaxLength(160, ErrorMessage = "Restaurant name cannot exceed 160 characters.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Restaurant email is required.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Restaurant address is required.")]
    [MaxLength(300, ErrorMessage = "Restaurant address cannot exceed 300 characters.")]
    public string Address { get; set; } = string.Empty;

    [Required(ErrorMessage = "Contact number is required.")]
    [MaxLength(20, ErrorMessage = "Contact number cannot exceed 20 characters.")]
    public string Phone { get; set; } = string.Empty;

    [Range(1, 3, ErrorMessage = "Invalid status value.")]
    public int Status { get; set; } // 1 = Pending, 2 = Approved, 3 = Rejected
}

