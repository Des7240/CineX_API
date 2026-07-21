using CineX_API.Data;
using CineX_API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.OData.Deltas;
using Microsoft.AspNetCore.OData.Formatter;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using CineX_API.Validation;
using Microsoft.AspNetCore.Authorization;

namespace CineX_API.Controllers;

[Authorize]
public class LocationsController : ODataController
{
    private readonly CineXDbContext _context;

    public LocationsController(CineXDbContext context)
    {
        _context = context;
    }

    [EnableQuery]
    public IActionResult Get()
    {
        return Ok(_context.Locations);
    }

    [EnableQuery]
    public IActionResult Get([FromODataUri] int key)
    {
        var location = _context.Locations.FirstOrDefault(l => l.Id == key);
        if (location == null) return NotFound();
        return Ok(location);
    }

    public async Task<IActionResult> Post([FromBody] Location location)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        location.Name = DomainValidation.Normalize(location.Name) ?? string.Empty;
        location.Notes = DomainValidation.Normalize(location.Notes);
        location.Setting = (DomainValidation.Normalize(location.Setting) ?? "INT").ToUpperInvariant();
        location.Time = (DomainValidation.Normalize(location.Time) ?? "DAY").ToUpperInvariant();
        var errors = DomainValidation.Location(location);
        if (!await _context.Projects.AnyAsync(p => p.Id == location.ProjectId)) errors.Add("ProjectId không tồn tại.");
        if (await _context.Locations.AnyAsync(l => l.ProjectId == location.ProjectId && l.Name.ToLower() == location.Name.ToLower() && l.Setting == location.Setting && l.Time == location.Time)) errors.Add("Bối cảnh đã tồn tại trong dự án.");
        if (errors.Count > 0) return BadRequest(new { message = "Dữ liệu bối cảnh không hợp lệ.", errors });
        _context.Locations.Add(location);
        try { await _context.SaveChangesAsync(); }
        catch (DbUpdateException) { return Conflict(new { message = "Bối cảnh đã tồn tại, vui lòng thử lại." }); }
        return Created(location);
    }

    public async Task<IActionResult> Patch([FromODataUri] int key, [FromBody] Delta<Location> delta)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        
        var location = await _context.Locations.FindAsync(key);
        if (location == null) return NotFound();
        
        var projectId = location.ProjectId;
        delta.Patch(location);
        if (location.ProjectId != projectId)
            return BadRequest(new { message = "Không được chuyển bối cảnh sang dự án khác." });
        location.ProjectId = projectId;
        location.Name = DomainValidation.Normalize(location.Name) ?? string.Empty;
        location.Notes = DomainValidation.Normalize(location.Notes);
        location.Setting = (DomainValidation.Normalize(location.Setting) ?? "INT").ToUpperInvariant();
        location.Time = (DomainValidation.Normalize(location.Time) ?? "DAY").ToUpperInvariant();
        var errors = DomainValidation.Location(location);
        if (errors.Count > 0) return BadRequest(new { message = "Dữ liệu bối cảnh không hợp lệ.", errors });
        if (await _context.Locations.AnyAsync(l => l.Id != key && l.ProjectId == projectId && l.Name.ToLower() == location.Name.ToLower() && l.Setting == location.Setting && l.Time == location.Time))
            return Conflict(new { message = "Bối cảnh đã tồn tại trong dự án." });
        await _context.SaveChangesAsync();
        
        return Updated(location);
    }

    public async Task<IActionResult> Delete([FromODataUri] int key)
    {
        var location = await _context.Locations.FindAsync(key);
        if (location == null) return NotFound();
        
        bool hasScenes = await _context.Scenes.AnyAsync(s => s.LocationId == key && !s.IsDeleted);
        if (hasScenes)
        {
            return BadRequest(new { message = "Bối cảnh đang được liên kết với phân cảnh kịch bản, không thể xóa!" });
        }

        _context.Locations.Remove(location);
        await _context.SaveChangesAsync();
        
        return NoContent();
    }
}
