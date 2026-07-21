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
public class ProjectsController : ODataController
{
    private readonly CineXDbContext _context;

    public ProjectsController(CineXDbContext context)
    {
        _context = context;
    }

    [EnableQuery]
    public IActionResult Get()
    {
        return Ok(_context.Projects);
    }

    [EnableQuery]
    public IActionResult Get([FromODataUri] int key)
    {
        var project = _context.Projects.FirstOrDefault(p => p.Id == key);
        if (project == null) return NotFound();
        return Ok(project);
    }

    public async Task<IActionResult> Post([FromBody] Project project)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        project.Title = DomainValidation.Normalize(project.Title) ?? string.Empty;
        project.Director = DomainValidation.Normalize(project.Director);
        project.Description = DomainValidation.Normalize(project.Description);
        project.Genre = DomainValidation.Normalize(project.Genre);
        project.Status = (DomainValidation.Normalize(project.Status) ?? "PLANNING").ToUpperInvariant();
        var validationErrors = DomainValidation.Project(project);
        if (validationErrors.Count > 0) return BadRequest(new { message = "Dữ liệu dự án không hợp lệ.", errors = validationErrors });
        if (await _context.Projects.AnyAsync(p => p.Title.ToLower() == project.Title.ToLower()))
            return Conflict(new { message = "Tên dự án đã tồn tại." });
        
        _context.Projects.Add(project);
        try { await _context.SaveChangesAsync(); }
        catch (DbUpdateException) { return Conflict(new { message = "Tên dự án đã tồn tại, vui lòng thử lại." }); }
        
        return Created(project);
    }

    public async Task<IActionResult> Patch([FromODataUri] int key, [FromBody] Delta<Project> delta)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        
        var project = await _context.Projects.FindAsync(key);
        if (project == null) return NotFound();
        
        var createdAt = project.CreatedAt;
        delta.Patch(project);
        project.Id = key;
        project.CreatedAt = createdAt;
        project.Title = DomainValidation.Normalize(project.Title) ?? string.Empty;
        project.Director = DomainValidation.Normalize(project.Director);
        project.Description = DomainValidation.Normalize(project.Description);
        project.Genre = DomainValidation.Normalize(project.Genre);
        project.Status = (DomainValidation.Normalize(project.Status) ?? "PLANNING").ToUpperInvariant();
        var validationErrors = DomainValidation.Project(project);
        if (validationErrors.Count > 0) return BadRequest(new { message = "Dữ liệu dự án không hợp lệ.", errors = validationErrors });
        if (await _context.Projects.AnyAsync(p => p.Id != key && p.Title.ToLower() == project.Title.ToLower()))
            return Conflict(new { message = "Tên dự án đã tồn tại." });
        try { await _context.SaveChangesAsync(); }
        catch (DbUpdateException) { return Conflict(new { message = "Tên dự án đã tồn tại, vui lòng thử lại." }); }
        
        return Updated(project);
    }

    public async Task<IActionResult> Delete([FromODataUri] int key)
    {
        var project = await _context.Projects.FindAsync(key);
        if (project == null) return NotFound();
        
        _context.Projects.Remove(project);
        await _context.SaveChangesAsync();
        
        return NoContent();
    }
}
