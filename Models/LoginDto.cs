using System.ComponentModel.DataAnnotations;

namespace CineX_API.Models;

public class LoginDto
{
    [Required]
    [StringLength(32, MinimumLength = 3)]
    public string Username { get; set; } = string.Empty;

    [Required]
    [MaxLength(128)]
    public string Password { get; set; } = string.Empty;
}
