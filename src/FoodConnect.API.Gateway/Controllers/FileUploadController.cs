using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FoodConnect.Shared.DTOs;
using System.IO;

namespace FoodConnect.API.Gateway.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class FileUploadController : ControllerBase
{
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<FileUploadController> _logger;
    private const long MaxFileSize = 5 * 1024 * 1024; // 5MB
    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };

    public FileUploadController(IWebHostEnvironment environment, ILogger<FileUploadController> logger)
    {
        _environment = environment;
        _logger = logger;
    }

    [HttpPost("upload-image")]
    public async Task<ActionResult<ApiResponse<string>>> UploadImage(IFormFile file)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(new ApiResponse<string>
                {
                    Success = false,
                    Message = "No file uploaded"
                });
            }

            // Validate file size
            if (file.Length > MaxFileSize)
            {
                return BadRequest(new ApiResponse<string>
                {
                    Success = false,
                    Message = $"File size exceeds maximum allowed size of {MaxFileSize / (1024 * 1024)}MB"
                });
            }

            // Validate file extension
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (string.IsNullOrEmpty(extension) || !AllowedExtensions.Contains(extension))
            {
                return BadRequest(new ApiResponse<string>
                {
                    Success = false,
                    Message = $"Invalid file type. Allowed types: {string.Join(", ", AllowedExtensions)}"
                });
            }

            // Create images directory if it doesn't exist
            var wwwrootPath = Path.Combine(_environment.ContentRootPath, "wwwroot");
            if (!Directory.Exists(wwwrootPath))
            {
                Directory.CreateDirectory(wwwrootPath);
            }
            var imagesPath = Path.Combine(wwwrootPath, "images", "dishes");
            if (!Directory.Exists(imagesPath))
            {
                Directory.CreateDirectory(imagesPath);
            }

            // Generate unique filename
            var fileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(imagesPath, fileName);

            // Save file
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // Return relative URL
            var imageUrl = $"/images/dishes/{fileName}";

            return Ok(new ApiResponse<string>
            {
                Success = true,
                Message = "Image uploaded successfully",
                Data = imageUrl
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error uploading image");
            return StatusCode(500, new ApiResponse<string>
            {
                Success = false,
                Message = $"Error uploading image: {ex.Message}"
            });
        }
    }

    [HttpDelete("delete-image")]
    [Authorize(Roles = "Restaurant,Admin")]
    public ActionResult<ApiResponse<bool>> DeleteImage([FromQuery] string imageUrl)
    {
        try
        {
            if (string.IsNullOrEmpty(imageUrl))
            {
                return BadRequest(new ApiResponse<bool>
                {
                    Success = false,
                    Message = "Image URL is required"
                });
            }

            // Only allow deletion of images in the dishes folder for security
            if (!imageUrl.StartsWith("/images/dishes/"))
            {
                return BadRequest(new ApiResponse<bool>
                {
                    Success = false,
                    Message = "Invalid image path"
                });
            }

            var fileName = Path.GetFileName(imageUrl);
            var wwwrootPath = Path.Combine(_environment.ContentRootPath, "wwwroot");
            var filePath = Path.Combine(wwwrootPath, "images", "dishes", fileName);

            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
                return Ok(new ApiResponse<bool>
                {
                    Success = true,
                    Message = "Image deleted successfully",
                    Data = true
                });
            }

            return NotFound(new ApiResponse<bool>
            {
                Success = false,
                Message = "Image not found"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting image");
            return StatusCode(500, new ApiResponse<bool>
            {
                Success = false,
                Message = $"Error deleting image: {ex.Message}"
            });
        }
    }
}

