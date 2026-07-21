using System.ComponentModel.DataAnnotations;

namespace CineX_API.Models;

public class RegisterDto
{
    [Required]
    [StringLength(32, MinimumLength = 3)]
    [RegularExpression("^[a-zA-Z0-9_.]+$", ErrorMessage = "Username chỉ được chứa chữ cái, số, dấu gạch dưới và dấu chấm.")]
    public string Username { get; set; } = string.Empty;

    [Required]
    [MinLength(6, ErrorMessage = "Mật khẩu phải từ 6 ký tự trở lên")]
    [MaxLength(128)]
    public string Password { get; set; } = string.Empty;

    [Required]
    [StringLength(200, MinimumLength = 2)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [RegularExpression("^(SCREENWRITER|PRODUCER)$", ErrorMessage = "Vai trò không hợp lệ.")]
    // SCREENWRITER or PRODUCER
    public string Role { get; set; } = "SCREENWRITER";
}
