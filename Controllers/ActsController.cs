using CineX_API.Data;
using CineX_API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Deltas;
using Microsoft.AspNetCore.OData.Formatter;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;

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
        
        _context.Acts.Add(act);
        await _context.SaveChangesAsync();
        
        return Created(act);
    }

    public async Task<IActionResult> Patch([FromODataUri] int key, [FromBody] Delta<Act> delta)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        
        var act = await _context.Acts.FindAsync(key);
        if (act == null || act.IsDeleted) return NotFound();
        
        delta.Patch(act);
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
