using CineX_API.Models;
using CineX_API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CineX_API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class FileUploadController : ControllerBase
{
    private const long MaxImageBytes = 5 * 1024 * 1024;
    private static readonly HashSet<string> AllowedImageTypes =
        new(StringComparer.OrdinalIgnoreCase)
        {
            "image/jpeg",
            "image/png",
            "image/webp"
        };

    private readonly IR2StorageService _r2StorageService;
    private readonly ILogger<FileUploadController> _logger;

    public FileUploadController(
        IR2StorageService r2StorageService,
        ILogger<FileUploadController> logger)
    {
        _r2StorageService = r2StorageService;
        _logger = logger;
    }


    [HttpPost("presign")]
    public async Task<IActionResult> CreatePresignedUpload(
        [FromBody] PresignedUploadRequest request)
    {
        if (request.FileSize <= 0)
            return BadRequest(new { Message = "File is empty." });
        if (request.FileSize > MaxImageBytes)
            return StatusCode(StatusCodes.Status413PayloadTooLarge,
                new { Message = "Image must not exceed 5 MB." });
        var contentType = request.ContentType.Split(';')[0].Trim().ToLowerInvariant();
        if (!AllowedImageTypes.Contains(contentType))
            return StatusCode(StatusCodes.Status415UnsupportedMediaType,
                new { Message = "Only JPEG, PNG and WebP images are supported." });

        using var timeoutCts =
            CancellationTokenSource.CreateLinkedTokenSource(HttpContext.RequestAborted);
        timeoutCts.CancelAfter(TimeSpan.FromSeconds(15));

        try
        {
            var result = await _r2StorageService.CreatePresignedUploadAsync(
                request.FileName,
                contentType,
                request.Prefix,
                timeoutCts.Token);
            return Ok(result);
        }
        catch (OperationCanceledException)
            when (!HttpContext.RequestAborted.IsCancellationRequested)
        {
            return StatusCode(StatusCodes.Status408RequestTimeout,
                new { Message = "R2 did not respond while creating the upload URL." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Could not create an R2 presigned upload URL.");
            return Problem(
                statusCode: StatusCodes.Status502BadGateway,
                title: "Could not connect to file storage.");
        }
    }
    [HttpPost("upload")]
    [RequestSizeLimit(6 * 1024 * 1024)]
    public async Task<IActionResult> UploadFile(
        IFormFile file,
        [FromForm] string prefix = "cinex")
    {
        if (file == null || file.Length == 0)
            return BadRequest(new { Message = "File is empty or not provided." });
        if (file.Length > MaxImageBytes)
            return StatusCode(StatusCodes.Status413PayloadTooLarge,
                new { Message = "Image must not exceed 5 MB." });
        var contentType = file.ContentType.Split(';')[0].Trim().ToLowerInvariant();
        if (!AllowedImageTypes.Contains(contentType))
            return StatusCode(StatusCodes.Status415UnsupportedMediaType,
                new { Message = "Only JPEG, PNG and WebP images are supported." });

        using var timeoutCts =
            CancellationTokenSource.CreateLinkedTokenSource(HttpContext.RequestAborted);
        timeoutCts.CancelAfter(TimeSpan.FromSeconds(60));

        try
        {
            var url = await _r2StorageService.UploadFileAsync(
                file,
                prefix,
                timeoutCts.Token);
            return Ok(new { Url = url });
        }
        catch (OperationCanceledException)
            when (!HttpContext.RequestAborted.IsCancellationRequested)
        {
            return StatusCode(StatusCodes.Status408RequestTimeout,
                new { Message = "R2 upload timed out. Please retry." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Could not upload {FileName} to R2.", file.FileName);
            return Problem(
                statusCode: StatusCodes.Status502BadGateway,
                title: "Could not upload file to storage.");
        }
    }
}
