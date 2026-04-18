using FoodConnect.Shared.DTOs;
using System.Net.Http.Json;

namespace FoodConnect.UI.Services;

public class NotificationService : INotificationService
{
    private readonly HttpClient _httpClient;

    public NotificationService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<ApiResponse<object>?> GetMyNotificationsAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("api/notifications");
            return await response.Content.ReadFromJsonAsync<ApiResponse<object>>();
        }
        catch
        {
            return null;
        }
    }

    public async Task<ApiResponse<int>?> GetUnreadCountAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("api/notifications/unread-count");
            return await response.Content.ReadFromJsonAsync<ApiResponse<int>>();
        }
        catch
        {
            return null;
        }
    }

    public async Task<ApiResponse<bool>?> MarkAsReadAsync(int id)
    {
        try
        {
            var response = await _httpClient.PostAsync($"api/notifications/{id}/mark-read", null);
            return await response.Content.ReadFromJsonAsync<ApiResponse<bool>>();
        }
        catch
        {
            return null;
        }
    }
}

