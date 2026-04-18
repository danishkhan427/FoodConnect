using FoodConnect.Application.Interfaces;
using FoodConnect.Application.Interfaces.Repositories;
using FoodConnect.Domain.Entities;
using FoodConnect.Shared.DTOs;
using System.Collections.Generic;
using System.Linq;

namespace FoodConnect.Application.Services;

public class NotificationService : INotificationService
{
    private readonly INotificationRepository _notificationRepository;

    public NotificationService(INotificationRepository notificationRepository)
    {
        _notificationRepository = notificationRepository;
    }

    public async Task CreateNotificationAsync(int userId, string title, string message)
    {
        var notification = new Notification
        {
            UserId = userId,
            Title = title,
            Message = message,
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        };

        await _notificationRepository.AddAsync(notification);
    }

    public async Task CreateNotificationsBatchAsync(IReadOnlyList<(int UserId, string Title, string Message)> items)
    {
        if (items == null || items.Count == 0)
        {
            return;
        }

        var utc = DateTime.UtcNow;
        var entities = items.Select(i => new Notification
        {
            UserId = i.UserId,
            Title = i.Title,
            Message = i.Message,
            IsRead = false,
            CreatedAt = utc
        }).ToList();

        await _notificationRepository.AddRangeAsync(entities);
    }

    public async Task<ApiResponse<IEnumerable<Notification>>> GetUserNotificationsAsync(int userId)
    {
        var notifications = await _notificationRepository.GetByUserIdAsync(userId);
        return new ApiResponse<IEnumerable<Notification>>
        {
            Success = true,
            Data = notifications
        };
    }

    public async Task<ApiResponse<int>> GetUnreadCountAsync(int userId)
    {
        var count = await _notificationRepository.GetUnreadCountAsync(userId);
        return new ApiResponse<int>
        {
            Success = true,
            Data = count
        };
    }

    public async Task<ApiResponse<bool>> MarkAsReadAsync(int notificationId, int userId)
    {
        var response = new ApiResponse<bool>();

        var notification = await _notificationRepository.GetByIdAsync(notificationId);
        if (notification == null)
        {
            response.Success = false;
            response.Message = "Notification not found";
            return response;
        }

        if (notification.UserId != userId)
        {
            response.Success = false;
            response.Message = "You are not authorized to update this notification";
            return response;
        }

        notification.IsRead = true;
        await _notificationRepository.UpdateAsync(notification);

        response.Success = true;
        response.Message = "Notification marked as read";
        response.Data = true;

        return response;
    }
}

