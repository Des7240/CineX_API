using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CineX_API.Models;

/// <summary>
/// Aggregate production data for one project. JSON keeps phase 1 isolated
/// from the existing screenplay entities while PostgreSQL remains authoritative.
/// </summary>
public class ProductionPlan
{
    [Key]
    [ForeignKey(nameof(Project))]
    public int ProjectId { get; set; }

    [Required]
    public string LocationDatesJson { get; set; } = "{}";

    [Required]
    public string SceneStatusesJson { get; set; } = "{}";

    [ConcurrencyCheck]
    public int Version { get; set; } = 1;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public int? UpdatedByUserId { get; set; }

    public virtual Project? Project { get; set; }
}
