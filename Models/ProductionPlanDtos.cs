namespace CineX_API.Models;

public sealed class UpdateProductionPlanRequest
{
    public Dictionary<int, string> LocationDates { get; set; } = [];
    public Dictionary<int, string> SceneStatuses { get; set; } = [];
    public int Version { get; set; }
}

public sealed record ProductionPlanResponse(
    int ProjectId,
    Dictionary<int, string> LocationDates,
    Dictionary<int, string> SceneStatuses,
    int Version,
    DateTime? UpdatedAt);
