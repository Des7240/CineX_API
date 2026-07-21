using System.ComponentModel.DataAnnotations;

namespace CineX_API.Models;

public sealed class PresignedUploadRequest
{
    [Required]
    public string FileName { get; set; } = string.Empty;

    [Required]
    public string ContentType { get; set; } = string.Empty;

    [Range(1, 5 * 1024 * 1024)]
    public long FileSize { get; set; }

    public string Prefix { get; set; } = "cinex";
}

public sealed record PresignedUploadResponse(
    string UploadUrl,
    string PublicUrl,
    string ObjectKey,
    DateTime ExpiresAt);
