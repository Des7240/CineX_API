using CineX_API.Data;
using CineX_API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Deltas;
using Microsoft.AspNetCore.OData.Formatter;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using Microsoft.EntityFrameworkCore;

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
        
        _context.Scenes.Add(scene);
        await _context.SaveChangesAsync();
        
        return Created(scene);
    }

    public async Task<IActionResult> Patch([FromODataUri] int key, [FromBody] Delta<Scene> delta)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        
        var scene = await _context.Scenes
            .Include(s => s.SceneCharacters)
            .FirstOrDefaultAsync(s => s.Id == key);
            
        if (scene == null || scene.IsDeleted) return NotFound();
        
        delta.Patch(scene);

        if (delta.GetChangedPropertyNames().Contains(nameof(Scene.SceneCharacters)))
        {
            var existing = _context.SceneCharacters.Where(sc => sc.SceneId == key).ToList();
            _context.SceneCharacters.RemoveRange(existing);

            if (scene.SceneCharacters != null && scene.SceneCharacters.Any())
            {
                var incomingCharacters = scene.SceneCharacters.ToList();
                foreach (var sc in incomingCharacters)
                {
                    _context.SceneCharacters.Add(new SceneCharacter
                    {
                        SceneId = key,
                        CharacterId = sc.CharacterId
                    });
                }
            }
        }

        await _context.SaveChangesAsync();
        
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
        
        scene.IsDeleted = false;
        await _context.SaveChangesAsync();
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
}
