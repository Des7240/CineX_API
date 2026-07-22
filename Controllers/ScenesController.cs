using CineX_API.Data;
using CineX_API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Deltas;
using Microsoft.AspNetCore.OData.Formatter;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using Microsoft.EntityFrameworkCore;
using CineX_API.Validation;

using Microsoft.AspNetCore.Authorization;

namespace CineX_API.Controllers;

[Authorize]
public class ScenesController : ODataController
{
    private readonly CineXDbContext _context;

    public ScenesController(CineXDbContext context)
    {
        _context = context;
    }

    [EnableQuery]
    public IActionResult Get()
    {
        return Ok(_context.Scenes.Where(s => !s.IsDeleted));
    }

    [EnableQuery]
    public IActionResult Get([FromODataUri] int key)
    {
        var scene = _context.Scenes.FirstOrDefault(s => s.Id == key && !s.IsDeleted);
        if (scene == null) return NotFound();
        return Ok(scene);
    }

    public async Task<IActionResult> Post([FromBody] Scene scene)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        scene.SceneNumber = DomainValidation.Normalize(scene.SceneNumber)?.ToUpperInvariant();
        scene.Title = DomainValidation.Normalize(scene.Title) ?? string.Empty;
        scene.Summary = DomainValidation.Normalize(scene.Summary);
        scene.Setting = (DomainValidation.Normalize(scene.Setting) ?? "INT").ToUpperInvariant();
        scene.Time = (DomainValidation.Normalize(scene.Time) ?? "DAY").ToUpperInvariant();
        scene.Status = (DomainValidation.Normalize(scene.Status) ?? "TODO").ToUpperInvariant();
        var errors = DomainValidation.Scene(scene);
        errors.AddRange(await ValidateScopeAsync(scene, scene.SceneCharacters?.Select(sc => sc.CharacterId)));
        if (await _context.Scenes.AnyAsync(s => s.ActId == scene.ActId && !s.IsDeleted && s.SceneNumber == scene.SceneNumber))
            errors.Add("Số cảnh đã tồn tại trong hồi.");
        if (errors.Count > 0) return BadRequest(new { message = "Dữ liệu cảnh không hợp lệ.", errors });
        _context.Scenes.Add(scene);
        try { await _context.SaveChangesAsync(); }
        catch (DbUpdateException) { return Conflict(new { message = "Số cảnh đã tồn tại, vui lòng tải lại và thử lại." }); }

        return Created(scene);
    }

    public async Task<IActionResult> Patch([FromODataUri] int key, [FromBody] Delta<Scene> delta)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        
        var scene = await _context.Scenes
            .Include(s => s.SceneCharacters)
            .FirstOrDefaultAsync(s => s.Id == key);
            
        if (scene == null || scene.IsDeleted) return NotFound();
        var originalActId = scene.ActId;
        
        // Manually patch properties except SceneCharacters to avoid EF Core tracking conflicts
        foreach (var propName in delta.GetChangedPropertyNames())
        {
            if (propName != nameof(Scene.SceneCharacters))
            {
                if (delta.TryGetPropertyValue(propName, out var val))
                {
                    var propertyInfo = typeof(Scene).GetProperty(propName);
                    if (propertyInfo != null && propertyInfo.CanWrite)
                    {
                        propertyInfo.SetValue(scene, val);
                    }
                }
            }
        }
        if (scene.ActId != originalActId)
            return BadRequest(new { message = "Không được chuyển cảnh sang hồi khác." });
        scene.ActId = originalActId;
        scene.SceneNumber = DomainValidation.Normalize(scene.SceneNumber)?.ToUpperInvariant();
        scene.Title = DomainValidation.Normalize(scene.Title) ?? string.Empty;
        scene.Summary = DomainValidation.Normalize(scene.Summary);
        scene.Setting = (DomainValidation.Normalize(scene.Setting) ?? "INT").ToUpperInvariant();
        scene.Time = (DomainValidation.Normalize(scene.Time) ?? "DAY").ToUpperInvariant();
        scene.Status = (DomainValidation.Normalize(scene.Status) ?? "TODO").ToUpperInvariant();
        var requestedCharacterIds = scene.SceneCharacters?.Select(sc => sc.CharacterId) ?? Enumerable.Empty<int>();
        if (delta.TryGetPropertyValue(nameof(Scene.SceneCharacters), out var requestedCharacters) && requestedCharacters is System.Collections.IEnumerable requestedEnumerable)
            requestedCharacterIds = ExtractCharacterIds(requestedEnumerable);
        var errors = DomainValidation.Scene(scene);
        errors.AddRange(await ValidateScopeAsync(scene, requestedCharacterIds));
        if (await _context.Scenes.AnyAsync(s => s.Id != key && s.ActId == scene.ActId && !s.IsDeleted && s.SceneNumber == scene.SceneNumber))
            errors.Add("Số cảnh đã tồn tại trong hồi.");
        if (errors.Count > 0) return BadRequest(new { message = "Dữ liệu cảnh không hợp lệ.", errors });

        if (delta.GetChangedPropertyNames().Contains(nameof(Scene.SceneCharacters)))
        {
            var existing = _context.SceneCharacters.Where(sc => sc.SceneId == key).ToList();
            _context.SceneCharacters.RemoveRange(existing);

            if (delta.TryGetPropertyValue(nameof(Scene.SceneCharacters), out var val) && val != null)
            {
                if (val is System.Collections.IEnumerable enumerable)
                {
                    foreach (var item in enumerable)
                    {
                        int charId = 0;
                        if (item is SceneCharacter sc)
                        {
                            charId = sc.CharacterId;
                        }
                        else
                        {
                            var prop = item.GetType().GetProperty("CharacterId");
                            if (prop != null)
                            {
                                var valObj = prop.GetValue(item);
                                if (valObj is int idVal) charId = idVal;
                            }
                        }

                        if (charId > 0)
                        {
                            _context.SceneCharacters.Add(new SceneCharacter
                            {
                                SceneId = key,
                                CharacterId = charId
                            });
                        }
                    }
                }
            }
        }

        try { await _context.SaveChangesAsync(); }
        catch (DbUpdateException) { return Conflict(new { message = "Số cảnh hoặc nhân vật liên kết bị trùng, vui lòng thử lại." }); }
        
        return Updated(scene);
    }

    public async Task<IActionResult> Delete([FromODataUri] int key)
    {
        var scene = await _context.Scenes.FindAsync(key);
        if (scene == null || scene.IsDeleted) return NotFound();
        
        scene.IsDeleted = true;
        await _context.SaveChangesAsync();
        
        return NoContent();
    }

    [HttpPost("api/Scenes/Restore/{id}")]
    public async Task<IActionResult> Restore(int id)
    {
        var scene = await _context.Scenes.FindAsync(id);
        if (scene == null) return NotFound();

        if (!scene.IsDeleted) return Ok(scene);
        if (await _context.Scenes.AnyAsync(s =>
                s.Id != scene.Id &&
                s.ActId == scene.ActId &&
                !s.IsDeleted &&
                s.SceneNumber == scene.SceneNumber))
        {
            return Conflict(new
            {
                message = $"Không thể khôi phục cảnh {scene.SceneNumber} vì số cảnh này đã được sử dụng lại trong hồi."
            });
        }

        scene.IsDeleted = false;
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Conflict(new
            {
                message = $"Không thể khôi phục cảnh {scene.SceneNumber} vì số cảnh này đã được sử dụng lại."
            });
        }
        return Ok(scene);
    }

    [HttpGet("api/Scenes/Deleted/{projectId}")]
    public IActionResult GetDeleted(int projectId)
    {
        var deletedScenes = _context.Scenes
            .Include(s => s.Act)
            .Include(s => s.Location)
            .Include(s => s.SceneCharacters)!
                .ThenInclude(sc => sc.Character)
            .Where(s => s.Act!.ProjectId == projectId && s.IsDeleted)
            .ToList();
        return Ok(deletedScenes);
    }
    private async Task<List<string>> ValidateScopeAsync(Scene scene, IEnumerable<int>? characterIds)
    {
        var errors = new List<string>();
        var act = await _context.Acts.AsNoTracking().FirstOrDefaultAsync(a => a.Id == scene.ActId && !a.IsDeleted);
        if (act is null)
        {
            errors.Add("ActId không tồn tại hoặc đã bị xóa.");
            return errors;
        }

        if (scene.LocationId is int locationId)
        {
            var location = await _context.Locations.AsNoTracking().FirstOrDefaultAsync(l => l.Id == locationId);
            if (location is null || location.ProjectId != act.ProjectId)
                errors.Add("Bối cảnh không tồn tại hoặc không thuộc cùng dự án với hồi.");
        }

        var ids = (characterIds ?? Enumerable.Empty<int>()).Where(id => id > 0).Distinct().ToList();
        if (ids.Count > 0)
        {
            var validCount = await _context.Characters.CountAsync(c => c.ProjectId == act.ProjectId && ids.Contains(c.Id));
            if (validCount != ids.Count)
                errors.Add("Có nhân vật không tồn tại hoặc không thuộc cùng dự án với hồi.");
        }
        return errors;
    }

    private static List<int> ExtractCharacterIds(System.Collections.IEnumerable items)
    {
        var ids = new List<int>();
        foreach (var item in items)
        {
            if (item is SceneCharacter sceneCharacter && sceneCharacter.CharacterId > 0)
            {
                ids.Add(sceneCharacter.CharacterId);
                continue;
            }
            var property = item?.GetType().GetProperty("CharacterId");
            if (property?.GetValue(item) is int id && id > 0) ids.Add(id);
        }
        return ids.Distinct().ToList();
    }
}
