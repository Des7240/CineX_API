using Amazon.S3;
using Amazon.S3.Model;
using Amazon.S3.Transfer;
using CineX_API.Models;
using System.Text.RegularExpressions;

namespace CineX_API.Services;

public sealed class R2StorageService : IR2StorageService, IDisposable
{
    private static readonly Regex UnsafePrefixCharacters =
        new("[^a-zA-Z0-9_-]", RegexOptions.Compiled);
    private static readonly IReadOnlyDictionary<string, string> ExtensionsByContentType =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["image/jpeg"] = ".jpg",
            ["image/png"] = ".png",
            ["image/webp"] = ".webp"
        };

    private readonly IAmazonS3 _s3Client;
    private readonly TransferUtility _transferUtility;
    private readonly string _bucketName;
    private readonly string _publicUrl;

    public R2StorageService(IConfiguration configuration)
    {
        var accessKey = Environment.GetEnvironmentVariable("R2_ACCESS_KEY") ?? configuration["R2:AccessKey"];
        var secretKey = Environment.GetEnvironmentVariable("R2_SECRET_KEY") ?? configuration["R2:SecretKey"];
        var endpointUrl = Environment.GetEnvironmentVariable("R2_ENDPOINT_URL") ?? configuration["R2:EndpointUrl"];
        _bucketName = Environment.GetEnvironmentVariable("R2_BUCKET_NAME") ?? configuration["R2:BucketName"] ?? "cinex-assets";
        _publicUrl = Environment.GetEnvironmentVariable("R2_PUBLIC_URL") ?? configuration["R2:PublicUrl"] ?? string.Empty;

        var config = new AmazonS3Config
        {
            ServiceURL = endpointUrl,
            ForcePathStyle = true,
            AuthenticationRegion = "auto",
        };

        _s3Client = new AmazonS3Client(accessKey, secretKey, config);
        _transferUtility = new TransferUtility(_s3Client);
    }

    public async Task<string> UploadFileAsync(
        IFormFile file,
        string prefix,
        CancellationToken cancellationToken = default)
    {
        if (file == null || file.Length == 0)
            throw new ArgumentException("File is empty or null");

        var contentType = file.ContentType.Split(';')[0].Trim().ToLowerInvariant();
        var fileName = CreateObjectKey(prefix, contentType);
        await using var fileStream = file.OpenReadStream();

        var uploadRequest = new TransferUtilityUploadRequest
        {
            InputStream = fileStream,
            Key = fileName,
            BucketName = _bucketName,
            ContentType = contentType,
            DisablePayloadSigning = true
        };

        await _transferUtility.UploadAsync(uploadRequest, cancellationToken);

        // Trả về URL nếu có cấu hình R2_PUBLIC_URL (ví dụ Custom Domain cho R2)
        // Nếu không, trả về key để tự build URL ở frontend
        return BuildPublicUrl(fileName);
    }

    public Task<PresignedUploadResponse> CreatePresignedUploadAsync(
        string fileName,
        string contentType,
        string prefix,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        contentType = contentType.Split(';')[0].Trim().ToLowerInvariant();
        if (!ExtensionsByContentType.ContainsKey(contentType))
            throw new ArgumentException("Unsupported image content type.", nameof(contentType));
        if (string.IsNullOrWhiteSpace(_publicUrl))
            throw new InvalidOperationException("R2_PUBLIC_URL is required for direct uploads.");


        var objectKey = CreateObjectKey(prefix, contentType);
        var expiresAt = DateTime.UtcNow.AddMinutes(10);
        var request = new GetPreSignedUrlRequest
        {
            BucketName = _bucketName,
            Key = objectKey,
            Verb = HttpVerb.PUT,
            Expires = expiresAt,
            ContentType = contentType
        };

        var uploadUrl = _s3Client.GetPreSignedURL(request);
        return Task.FromResult(new PresignedUploadResponse(
            uploadUrl,
            BuildPublicUrl(objectKey),
            objectKey,
            expiresAt));
    }

    public void Dispose()
    {
        _transferUtility.Dispose();
        _s3Client.Dispose();
    }

    private static string CreateObjectKey(string prefix, string contentType)
    {
        if (!ExtensionsByContentType.TryGetValue(contentType, out var extension))
            throw new ArgumentException("Unsupported image content type.", nameof(contentType));

        var safePrefix = UnsafePrefixCharacters.Replace(prefix ?? string.Empty, "-").Trim('-');
        if (safePrefix.Length > 40)
            safePrefix = safePrefix[..40];
        if (string.IsNullOrWhiteSpace(safePrefix))
            safePrefix = "cinex";

        return $"{safePrefix}_{Guid.NewGuid():N}{extension}";
    }

    private string BuildPublicUrl(string objectKey)
    {
        return string.IsNullOrWhiteSpace(_publicUrl)
            ? objectKey
            : $"{_publicUrl.TrimEnd('/')}/{objectKey}";
    }
}
