using System.ComponentModel.DataAnnotations;

namespace CineX_API.Models;

/// <summary>
/// Người dùng trong hệ thống CineX
/// </summary>
public class User
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string Username { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    [Required]
    public string FullName { get; set; } = string.Empty;

    // SCREENWRITER (Biên kịch) / PRODUCER (Nhà sản xuất / Trợ lý đạo diễn)
    [Required]
    public string Role { get; set; } = "SCREENWRITER";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
