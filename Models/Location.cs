using System.ComponentModel.DataAnnotations;

namespace CineX_API.Models;

/// <summary>
/// Bối cảnh quay phim (F2.2: Tên địa điểm, Setting INT/EXT, Time DAY/NIGHT, Địa chỉ, Ghi chú)
/// </summary>
public class Location
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    // INT (Trong nhà) / EXT (Ngoài trời)
    public string? Setting { get; set; }

    // DAY (Ban ngày) / NIGHT (Ban đêm)
    public string? Time { get; set; }

    public string? Notes { get; set; }

    public int? ProjectId { get; set; }
    public virtual Project? Project { get; set; }

    // Navigation property
    public virtual ICollection<Scene>? Scenes { get; set; }
}
