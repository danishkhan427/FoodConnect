using FoodConnect.Shared.DTOs;

namespace FoodConnect.UI.Services;

public interface IUserService
{
    Task<ApiResponse<object>?> GetAllCustomersAsync();
    Task<ApiResponse<object>?> GetCustomerByIdAsync(int customerId);
    Task<ApiResponse<bool>?> DeleteCustomerAsync(int customerId);
    Task<ApiResponse<CustomerProfileStatsDto>?> GetMyCustomerStatsAsync();
}

