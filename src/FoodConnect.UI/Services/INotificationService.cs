using FoodConnect.Shared.DTOs;

namespace FoodConnect.UI.Services;

public interface INotificationService
{
    Task<ApiResponse<object>?> GetMyNotificationsAsync();
    Task<ApiResponse<int>?> GetUnreadCountAsync();
    Task<ApiResponse<bool>?> MarkAsReadAsync(int id);
}

