using System.Globalization;
using System.Security.Claims;
using System.Text.Json;
using CineX_API.Data;
using CineX_API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CineX_API.Controllers;

[ApiController]
[Route("api/projects/{projectId:int}/production-plan")]
[Authorize]
public sealed class ProductionPlansController : ControllerBase
{
    private static readonly HashSet<string> AllowedShootingStatuses =
        new(StringComparer.OrdinalIgnoreCase) { "TODO", "IN_PROGRESS", "DONE" };
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly CineXDbContext _context;

    public ProductionPlansController(CineXDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<ProductionPlanResponse>> Get(int projectId)
    {
        if (!await _context.Projects.AnyAsync(p => p.Id == projectId))
            return NotFound(new { message = "Dự án không tồn tại." });

        var plan = await _context.ProductionPlans.AsNoTracking()
            .SingleOrDefaultAsync(p => p.ProjectId == projectId);
        return Ok(plan is null ? EmptyPlan(projectId) : ToResponse(plan));
    }

    [HttpPut]
    [Authorize(Roles = "PRODUCER")]
    public async Task<ActionResult<ProductionPlanResponse>> Put(
        int projectId,
        [FromBody] UpdateProductionPlanRequest request)
    {
        request.LocationDates ??= [];
        request.SceneStatuses ??= [];
        if (request.Version < 0)
            return BadRequest(new { message = "Version không hợp lệ." });

        var project = await _context.Projects.AsNoTracking()
            .SingleOrDefaultAsync(p => p.Id == projectId);
        if (project is null)
            return NotFound(new { message = "Dự án không tồn tại." });

        var errors = await Validate(project, request);
        if (errors.Count > 0)
            return BadRequest(new { message = "Dữ liệu kế hoạch sản xuất không hợp lệ.", errors });

        var normalizedDates = request.LocationDates
            .ToDictionary(pair => pair.Key, pair => pair.Value.Trim());
        var normalizedStatuses = request.SceneStatuses
            .ToDictionary(pair => pair.Key, pair => pair.Value.Trim().ToUpperInvariant());

        var plan = await _context.ProductionPlans
            .SingleOrDefaultAsync(p => p.ProjectId == projectId);
        var currentVersion = plan?.Version ?? 0;
        if (request.Version != currentVersion)
        {
            return Conflict(new
            {
                message = "Kế hoạch sản xuất đã được cập nhật trên thiết bị khác.",
                current = plan is null ? EmptyPlan(projectId) : ToResponse(plan)
            });
        }

        if (plan is null)
        {
            plan = new ProductionPlan { ProjectId = projectId };
            _context.ProductionPlans.Add(plan);
        }

        plan.LocationDatesJson = JsonSerializer.Serialize(normalizedDates, JsonOptions);
        plan.SceneStatusesJson = JsonSerializer.Serialize(normalizedStatuses, JsonOptions);
        plan.Version = currentVersion + 1;
        plan.UpdatedAt = DateTime.UtcNow;
        plan.UpdatedByUserId = CurrentUserId();

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return await ConflictWithCurrent(projectId);
        }
        catch (DbUpdateException)
        {
            return await ConflictWithCurrent(projectId);
        }

        return Ok(ToResponse(plan));
    }

    private async Task<List<string>> Validate(
        Project project,
        UpdateProductionPlanRequest request)
    {
        var errors = new List<string>();
        if (request.LocationDates.Count > 10_000 || request.SceneStatuses.Count > 100_000)
            errors.Add("Kế hoạch sản xuất vượt quá giới hạn cho phép.");

        var locationIds = request.LocationDates.Keys.ToHashSet();
        if (locationIds.Any(id => id <= 0))
            errors.Add("LocationId không hợp lệ.");
        var validLocationIds = await _context.Locations
            .Where(l => l.ProjectId == project.Id && locationIds.Contains(l.Id))
            .Select(l => l.Id)
            .ToHashSetAsync();
        if (!locationIds.SetEquals(validLocationIds))
            errors.Add("Một hoặc nhiều bối cảnh không thuộc dự án.");

        var parsedDates = new List<DateOnly>();
        foreach (var value in request.LocationDates.Values)
        {
            if (!DateOnly.TryParseExact(
                    value?.Trim(),
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out var date))
            {
                errors.Add("Ngày quay phải có định dạng yyyy-MM-dd.");
                continue;
            }
            parsedDates.Add(date);
            if (project.StartDate is not null && date < DateOnly.FromDateTime(project.StartDate.Value))
                errors.Add("Ngày quay không được trước ngày bắt đầu dự án.");
            if (project.EndDate is not null && date > DateOnly.FromDateTime(project.EndDate.Value))
                errors.Add("Ngày quay không được sau ngày kết thúc dự án.");
        }
        if (parsedDates.Count != parsedDates.Distinct().Count())
            errors.Add("Mỗi bối cảnh phải được gán một ngày quay khác nhau.");

        var sceneIds = request.SceneStatuses.Keys.ToHashSet();
        if (sceneIds.Any(id => id <= 0))
            errors.Add("SceneId không hợp lệ.");
        var projectScenes = await _context.Scenes
            .Where(s => sceneIds.Contains(s.Id) && !s.IsDeleted && s.Act != null && s.Act.ProjectId == project.Id)
            .Select(s => new { s.Id, s.Status })
            .ToListAsync();
        if (!sceneIds.SetEquals(projectScenes.Select(s => s.Id)))
            errors.Add("Một hoặc nhiều phân cảnh không thuộc dự án hoặc đã bị xóa.");

        foreach (var pair in request.SceneStatuses)
        {
            var status = pair.Value?.Trim().ToUpperInvariant();
            if (status is null || !AllowedShootingStatuses.Contains(status))
            {
                errors.Add("Trạng thái quay không hợp lệ.");
                continue;
            }
            var scene = projectScenes.FirstOrDefault(s => s.Id == pair.Key);
            if (status != "TODO" && !string.Equals(scene?.Status, "DONE", StringComparison.OrdinalIgnoreCase))
                errors.Add($"Cảnh {pair.Key} chưa hoàn thành kịch bản nên chưa thể bắt đầu quay.");
        }

        return errors.Distinct().ToList();
    }

    private async Task<ActionResult<ProductionPlanResponse>> ConflictWithCurrent(int projectId)
    {
        _context.ChangeTracker.Clear();
        var current = await _context.ProductionPlans.AsNoTracking()
            .SingleOrDefaultAsync(p => p.ProjectId == projectId);
        return Conflict(new
        {
            message = "Kế hoạch sản xuất đã được cập nhật trên thiết bị khác.",
            current = current is null ? EmptyPlan(projectId) : ToResponse(current)
        });
    }

    private int? CurrentUserId()
    {
        var raw = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(raw, out var id) ? id : null;
    }

    private static ProductionPlanResponse EmptyPlan(int projectId) =>
        new(projectId, [], [], 0, null);

    private static ProductionPlanResponse ToResponse(ProductionPlan plan) =>
        new(
            plan.ProjectId,
            Deserialize(plan.LocationDatesJson),
            Deserialize(plan.SceneStatusesJson),
            plan.Version,
            plan.UpdatedAt);

    private static Dictionary<int, string> Deserialize(string json)
    {
        try
        {
            return JsonSerializer.Deserialize<Dictionary<int, string>>(json, JsonOptions) ?? [];
        }
        catch (JsonException)
        {
            return [];
        }
    }
}
