using FoodConnect.Shared.DTOs;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace FoodConnect.UI.Services;

public interface IFileUploadService
{
    Task<ApiResponse<string>?> UploadImageAsync(Stream fileStream, string fileName);
}

public class FileUploadService : IFileUploadService
{
    private readonly HttpClient _httpClient;
    private readonly IAuthService _authService;

    public FileUploadService(HttpClient httpClient, IAuthService authService)
    {
        _httpClient = httpClient;
        _authService = authService;
    }

    public async Task<ApiResponse<string>?> UploadImageAsync(Stream fileStream, string fileName)
    {
        try
        {
            var token = _authService.GetToken();
            if (string.IsNullOrEmpty(token))
            {
                return new ApiResponse<string>
                {
                    Success = false,
                    Message = "Not authenticated"
                };
            }

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            using var content = new MultipartFormDataContent();
            using var streamContent = new StreamContent(fileStream);
            
            // Set content type based on file extension
            var extension = System.IO.Path.GetExtension(fileName).ToLowerInvariant();
            var contentType = extension switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".webp" => "image/webp",
                _ => "image/jpeg"
            };
            streamContent.Headers.ContentType = new MediaTypeHeaderValue(contentType);
            
            content.Add(streamContent, "file", fileName);

            var response = await _httpClient.PostAsync("api/fileupload/upload-image", content);
            
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<ApiResponse<string>>();
                return result;
            }
            else
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                return new ApiResponse<string>
                {
                    Success = false,
                    Message = $"Upload failed: {response.StatusCode}"
                };
            }
        }
        catch (Exception ex)
        {
            return new ApiResponse<string>
            {
                Success = false,
                Message = $"Error uploading image: {ex.Message}"
            };
        }
    }
}

