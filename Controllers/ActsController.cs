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
public class ActsController : ODataController
{
    private readonly CineXDbContext _context;

    public ActsController(CineXDbContext context)
    {
        _context = context;
    }

    [EnableQuery]
    public IActionResult Get()
    {
        return Ok(_context.Acts.Where(a => !a.IsDeleted));
    }

    [EnableQuery]
    public IActionResult Get([FromODataUri] int key)
    {
        var act = _context.Acts.FirstOrDefault(a => a.Id == key && !a.IsDeleted);
        if (act == null) return NotFound();
        return Ok(act);
    }

    public async Task<IActionResult> Post([FromBody] Act act)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        act.Title = DomainValidation.Normalize(act.Title) ?? string.Empty;
        
        act.Summary = DomainValidation.Normalize(act.Summary);
        act.Status = (DomainValidation.Normalize(act.Status) ?? "WAITING").ToUpperInvariant();
        if (!await _context.Projects.AnyAsync(p => p.Id == act.ProjectId))
            return BadRequest(new { message = "ProjectId không tồn tại." });
        act.SequenceOrder = (await _context.Acts.Where(a => a.ProjectId == act.ProjectId).Select(a => (int?)a.SequenceOrder).MaxAsync() ?? 0) + 1;
        var errors = DomainValidation.Act(act);
        if (errors.Count > 0) return BadRequest(new { message = "Dữ liệu hồi không hợp lệ.", errors });
        if (await _context.Acts.AnyAsync(a => a.ProjectId == act.ProjectId && !a.IsDeleted && a.Title.ToLower() == act.Title.ToLower()))
            return Conflict(new { message = "Tên hồi đã tồn tại trong dự án." });
        _context.Acts.Add(act);
        try { await _context.SaveChangesAsync(); }
        catch (DbUpdateException) { return Conflict(new { message = "Thứ tự hồi đã tồn tại, vui lòng thử lại." }); }
        
        return Created(act);
    }

    public async Task<IActionResult> Patch([FromODataUri] int key, [FromBody] Delta<Act> delta)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        
        var act = await _context.Acts.FindAsync(key);
        if (act == null || act.IsDeleted) return NotFound();
        
        var projectId = act.ProjectId;
        delta.Patch(act);
        if (act.ProjectId != projectId)
            return BadRequest(new { message = "Không được chuyển hồi sang dự án khác." });
        act.ProjectId = projectId;
        act.Title = DomainValidation.Normalize(act.Title) ?? string.Empty;
        act.Summary = DomainValidation.Normalize(act.Summary);
        act.Status = (DomainValidation.Normalize(act.Status) ?? "WAITING").ToUpperInvariant();
        var errors = DomainValidation.Act(act);
        if (errors.Count > 0) return BadRequest(new { message = "Dữ liệu hồi không hợp lệ.", errors });
        if (await _context.Acts.AnyAsync(a => a.Id != key && a.ProjectId == projectId && !a.IsDeleted && a.Title.ToLower() == act.Title.ToLower()))
            return Conflict(new { message = "Tên hồi đã tồn tại trong dự án." });
        await _context.SaveChangesAsync();
        return Updated(act);
    }

    public async Task<IActionResult> Delete([FromODataUri] int key)
    {
        var act = await _context.Acts.FindAsync(key);
        if (act == null || act.IsDeleted) return NotFound();
        
        act.IsDeleted = true;
        // Soft delete all scenes inside this act
        var scenes = _context.Scenes.Where(s => s.ActId == key);
        foreach (var s in scenes)
        {
            s.IsDeleted = true;
        }

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpPost("api/Acts/Restore/{id}")]
    public async Task<IActionResult> Restore(int id)
    {
        var act = await _context.Acts.FindAsync(id);
        if (act == null) return NotFound();
        
        act.IsDeleted = false;
        // Restore all scenes inside this act
        var scenes = _context.Scenes.Where(s => s.ActId == id);
        foreach (var s in scenes)
        {
            s.IsDeleted = false;
        }

        await _context.SaveChangesAsync();
        return Ok(act);
    }

    [HttpGet("api/Acts/Deleted/{projectId}")]
    public IActionResult GetDeleted(int projectId)
    {
        var deletedActs = _context.Acts
            .Where(a => a.ProjectId == projectId && a.IsDeleted)
            .ToList();
        return Ok(deletedActs);
    }
}
