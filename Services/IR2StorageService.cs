using CineX_API.Models;

namespace CineX_API.Services;

public interface IR2StorageService
{
    /// <summary>
    /// Upload file lên Cloudflare R2 và trả về URL public
    /// </summary>
    Task<string> UploadFileAsync(
        IFormFile file,
        string prefix,
        CancellationToken cancellationToken = default);

    Task<PresignedUploadResponse> CreatePresignedUploadAsync(
        string fileName,
        string contentType,
        string prefix,
        CancellationToken cancellationToken = default);
}
