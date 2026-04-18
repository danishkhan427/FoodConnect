using FoodConnect.Shared.DTOs;
using System.Net.Http.Json;
using Microsoft.JSInterop;
using System.Text.Json;

namespace FoodConnect.UI.Services;

public class AuthService : IAuthService
{
    private readonly HttpClient _httpClient;
    private readonly IJSRuntime _jsRuntime;
    private string? _token;
    private LoginResponse? _currentUser;
    private const string TokenKey = "auth_token";
    private const string UserKey = "auth_user";

    public event Action? AuthStateChanged;

    public AuthService(HttpClient httpClient, IJSRuntime jsRuntime)
    {
        _httpClient = httpClient;
        _jsRuntime = jsRuntime;
        _ = LoadTokenFromStorage();
    }

    private async Task LoadTokenFromStorage()
    {
        try
        {
            // Read from sessionStorage so login only persists for the current browser session
            var token = await _jsRuntime.InvokeAsync<string>("sessionStorage.getItem", TokenKey);
            if (!string.IsNullOrEmpty(token))
            {
                // If token is expired, clear it immediately so we don't auto-login with an old session
                if (IsTokenExpired(token))
                {
                    await ClearTokenFromStorage();
                    NotifyAuthStateChanged();
                }
                else
                {
                    _token = token;
                    if (_httpClient.DefaultRequestHeaders.Contains("Authorization"))
                    {
                        _httpClient.DefaultRequestHeaders.Remove("Authorization");
                    }
                    _httpClient.DefaultRequestHeaders.Authorization =
                        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

                    // Load user info from sessionStorage
                    var userJson = await _jsRuntime.InvokeAsync<string>("sessionStorage.getItem", UserKey);
                    if (!string.IsNullOrEmpty(userJson))
                    {
                        _currentUser = JsonSerializer.Deserialize<LoginResponse>(userJson);
                    }

                    NotifyAuthStateChanged();
                }
            }
        }
        catch
        {
            // Ignore errors during initialization
        }
    }

    public async Task<ApiResponse<LoginResponse>?> LoginAsync(LoginRequest request)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/auth/login", request);
            var result = await response.Content.ReadFromJsonAsync<ApiResponse<LoginResponse>>();
            
            if (response.IsSuccessStatusCode && result?.Success == true && result.Data != null)
            {
                await SetTokenAsync(result.Data.Token, result.Data);
            }
            
            return result;
        }
        catch (Exception ex)
        {
            return new ApiResponse<LoginResponse>
            {
                Success = false,
                Message = $"Connection error: {ex.Message}. Please ensure the API is running.",
                Errors = new List<string> { ex.Message }
            };
        }
    }

    public async Task<ApiResponse<LoginResponse>?> RegisterAsync(RegisterRequest request)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/auth/register", request);
            
            // Read response as string first to handle errors better
            var responseContent = await response.Content.ReadAsStringAsync();
            
            if (string.IsNullOrWhiteSpace(responseContent))
            {
                return new ApiResponse<LoginResponse>
                {
                    Success = false,
                    Message = "Empty response from server"
                };
            }
            
            // Try to parse JSON
            ApiResponse<LoginResponse>? result = null;
            try
            {
                result = JsonSerializer.Deserialize<ApiResponse<LoginResponse>>(responseContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }
            catch (JsonException jsonEx)
            {
                // If JSON parsing fails, return error with the actual response content
                return new ApiResponse<LoginResponse>
                {
                    Success = false,
                    Message = $"Invalid response from server: {responseContent.Substring(0, Math.Min(100, responseContent.Length))}",
                    Errors = new List<string> { jsonEx.Message }
                };
            }
            
            // Handle successful registration with token (customers)
            if (response.IsSuccessStatusCode && result?.Success == true && result.Data != null)
            {
                await SetTokenAsync(result.Data.Token, result.Data);
            }
            
            return result;
        }
        catch (HttpRequestException httpEx)
        {
            return new ApiResponse<LoginResponse>
            {
                Success = false,
                Message = $"Connection error: {httpEx.Message}. Please ensure the API is running.",
                Errors = new List<string> { httpEx.Message }
            };
        }
        catch (Exception ex)
        {
            return new ApiResponse<LoginResponse>
            {
                Success = false,
                Message = $"Error: {ex.Message}",
                Errors = new List<string> { ex.Message }
            };
        }
    }

    public string? GetToken() => _token;

    public void SetToken(string token)
    {
        if (string.IsNullOrEmpty(token))
            return;
            
        _token = token;
        // Set token on this HttpClient instance
        if (_httpClient.DefaultRequestHeaders.Contains("Authorization"))
        {
            _httpClient.DefaultRequestHeaders.Remove("Authorization");
        }
        _httpClient.DefaultRequestHeaders.Authorization = 
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        
        // Save to sessionStorage so closing the browser clears the session
        _ = SaveTokenToStorage(token);

        NotifyAuthStateChanged();
    }

    public async Task SetTokenAsync(string token, LoginResponse? user = null)
    {
        SetToken(token);
        if (user != null)
        {
            _currentUser = user;
            await SaveUserToStorage(user);
        }
    }

    private async Task SaveTokenToStorage(string token)
    {
        try
        {
            await _jsRuntime.InvokeVoidAsync("sessionStorage.setItem", TokenKey, token);
        }
        catch
        {
            // Ignore errors
        }
    }

    private async Task SaveUserToStorage(LoginResponse user)
    {
        try
        {
            var userJson = JsonSerializer.Serialize(user);
            await _jsRuntime.InvokeVoidAsync("sessionStorage.setItem", UserKey, userJson);
        }
        catch
        {
            // Ignore errors
        }
    }

    public void ClearToken()
    {
        _token = null;
        _currentUser = null;
        if (_httpClient.DefaultRequestHeaders.Contains("Authorization"))
        {
            _httpClient.DefaultRequestHeaders.Remove("Authorization");
        }
        
        // Clear from sessionStorage
        _ = ClearTokenFromStorage();

        NotifyAuthStateChanged();
    }

    private async Task ClearTokenFromStorage()
    {
        try
        {
            await _jsRuntime.InvokeVoidAsync("sessionStorage.removeItem", TokenKey);
            await _jsRuntime.InvokeVoidAsync("sessionStorage.removeItem", UserKey);
        }
        catch
        {
            // Ignore errors
        }
    }

    public bool IsAuthenticated()
    {
        if (string.IsNullOrEmpty(_token))
        {
            return false;
        }

        if (IsTokenExpired(_token))
        {
            // Best-effort cleanup; fire-and-forget is fine here
            _ = ClearTokenFromStorage();
            _token = null;
            _currentUser = null;
            NotifyAuthStateChanged();
            return false;
        }

        return true;
    }

    /// <summary>
    /// Checks JWT exp claim to see if token is expired.
    /// </summary>
    private bool IsTokenExpired(string token)
    {
        try
        {
            var parts = token.Split('.');
            if (parts.Length < 2)
                return true;

            var payload = parts[1];

            // Base64Url decode
            payload = payload.Replace('-', '+').Replace('_', '/');
            switch (payload.Length % 4)
            {
                case 2: payload += "=="; break;
                case 3: payload += "="; break;
            }

            var bytes = Convert.FromBase64String(payload);
            using var doc = JsonDocument.Parse(bytes);

            if (!doc.RootElement.TryGetProperty("exp", out var expElement))
            {
                // No exp -> treat as expired to be safe
                return true;
            }

            var expSeconds = expElement.GetInt64();
            var expTime = DateTimeOffset.FromUnixTimeSeconds(expSeconds);
            return expTime <= DateTimeOffset.UtcNow;
        }
        catch
        {
            // Any parsing error -> consider token invalid/expired
            return true;
        }
    }

    private void NotifyAuthStateChanged() => AuthStateChanged?.Invoke();

    public string? GetUserRole() => _currentUser?.Role;

    public int? GetUserId() => _currentUser?.UserId;

    public string? GetUserName() => _currentUser?.Name;

    public string? GetUserEmail() => _currentUser?.Email;

    public async Task<ApiResponse<string>?> ForgotPasswordAsync(string email)
    {
        try
        {
            var request = new ForgotPasswordRequest { Email = email };
            var response = await _httpClient.PostAsJsonAsync("api/auth/forgot-password", request);
            return await response.Content.ReadFromJsonAsync<ApiResponse<string>>();
        }
        catch (Exception ex)
        {
            return new ApiResponse<string>
            {
                Success = false,
                Message = $"Error: {ex.Message}"
            };
        }
    }

    public async Task<ApiResponse<bool>?> ResetPasswordAsync(string email, string token, string newPassword)
    {
        try
        {
            var request = new ResetPasswordRequest
            {
                Email = email,
                Token = token,
                NewPassword = newPassword
            };
            var response = await _httpClient.PostAsJsonAsync("api/auth/reset-password", request);
            return await response.Content.ReadFromJsonAsync<ApiResponse<bool>>();
        }
        catch (Exception ex)
        {
            return new ApiResponse<bool>
            {
                Success = false,
                Message = $"Error: {ex.Message}"
            };
        }
    }
}

