using System.ComponentModel.DataAnnotations;

namespace CineX_API.Models;

public class RegisterDto
{
    [Required]
    public string Username { get; set; } = string.Empty;

    [Required]
    [MinLength(6, ErrorMessage = "Mật khẩu phải từ 6 ký tự trở lên")]
    public string Password { get; set; } = string.Empty;

    [Required]
    public string FullName { get; set; } = string.Empty;

    [Required]
    // SCREENWRITER or PRODUCER
    public string Role { get; set; } = "SCREENWRITER";
}
