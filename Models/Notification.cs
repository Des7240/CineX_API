using System;
using System.ComponentModel.DataAnnotations;

namespace CineX_API.Models;

/// <summary>
/// Thực thể thông báo lưu trữ trong database
/// </summary>
public class Notification
{
    [Key]
    public int Id { get; set; }

    /// <summary>
    /// Người dùng sở hữu thông báo này (mỗi user có bản sao riêng)
    /// </summary>
    [Required]
    public int UserId { get; set; }

    public int? ProjectId { get; set; }

    [Required]
    public string ProjectTitle { get; set; } = string.Empty;

    public int? ActId { get; set; }

    public int? SceneId { get; set; }

    [Required]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Body { get; set; } = string.Empty;

    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    public bool IsRead { get; set; } = false;

    // "CREATE", "UPDATE", "DELETE", "STATUS_CHANGE"
    [Required]
    public string ActionType { get; set; } = "UPDATE";
}
