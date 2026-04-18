using FoodConnect.Domain.Entities;
using FoodConnect.Shared.DTOs;
using System.Collections.Generic;

namespace FoodConnect.Application.Interfaces;

public interface INotificationService
{
    Task CreateNotificationAsync(int userId, string title, string message);
    Task CreateNotificationsBatchAsync(IReadOnlyList<(int UserId, string Title, string Message)> items);
    Task<ApiResponse<IEnumerable<Notification>>> GetUserNotificationsAsync(int userId);
    Task<ApiResponse<int>> GetUnreadCountAsync(int userId);
    Task<ApiResponse<bool>> MarkAsReadAsync(int notificationId, int userId);
}

