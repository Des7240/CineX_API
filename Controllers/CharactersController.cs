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
public class CharactersController : ODataController
{
    private readonly CineXDbContext _context;

    public CharactersController(CineXDbContext context)
    {
        _context = context;
    }

    [EnableQuery]
    public IActionResult Get()
    {
        return Ok(_context.Characters);
    }

    [EnableQuery]
    public IActionResult Get([FromODataUri] int key)
    {
        var character = _context.Characters.FirstOrDefault(c => c.Id == key);
        if (character == null) return NotFound();
        return Ok(character);
    }

    public async Task<IActionResult> Post([FromBody] Character character)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        character.Name = DomainValidation.Normalize(character.Name) ?? string.Empty;
        character.ActorName = DomainValidation.Normalize(character.ActorName);
        character.Description = DomainValidation.Normalize(character.Description);
        character.Role = (DomainValidation.Normalize(character.Role) ?? "MAIN").ToUpperInvariant();
        character.CastingStatus = (DomainValidation.Normalize(character.CastingStatus) ?? "PENDING").ToUpperInvariant();
        var errors = DomainValidation.Character(character);
        if (!await _context.Projects.AnyAsync(p => p.Id == character.ProjectId)) errors.Add("ProjectId không tồn tại.");
        if (await _context.Characters.AnyAsync(c => c.ProjectId == character.ProjectId && c.Name.ToLower() == character.Name.ToLower())) errors.Add("Tên nhân vật đã tồn tại trong dự án.");
        if (errors.Count > 0) return BadRequest(new { message = "Dữ liệu nhân vật không hợp lệ.", errors });
        _context.Characters.Add(character);
        try { await _context.SaveChangesAsync(); }
        catch (DbUpdateException) { return Conflict(new { message = "Tên nhân vật đã tồn tại, vui lòng thử lại." }); }
        return Created(character);
    }

    public async Task<IActionResult> Patch([FromODataUri] int key, [FromBody] Delta<Character> delta)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        
        var character = await _context.Characters.FindAsync(key);
        if (character == null) return NotFound();
        
        var projectId = character.ProjectId;
        delta.Patch(character);
        if (character.ProjectId != projectId)
            return BadRequest(new { message = "Không được chuyển nhân vật sang dự án khác." });
        character.ProjectId = projectId;
        character.Name = DomainValidation.Normalize(character.Name) ?? string.Empty;
        character.ActorName = DomainValidation.Normalize(character.ActorName);
        character.Description = DomainValidation.Normalize(character.Description);
        character.Role = (DomainValidation.Normalize(character.Role) ?? "MAIN").ToUpperInvariant();
        character.CastingStatus = (DomainValidation.Normalize(character.CastingStatus) ?? "PENDING").ToUpperInvariant();
        var errors = DomainValidation.Character(character);
        if (errors.Count > 0) return BadRequest(new { message = "Dữ liệu nhân vật không hợp lệ.", errors });
        if (await _context.Characters.AnyAsync(c => c.Id != key && c.ProjectId == projectId && c.Name.ToLower() == character.Name.ToLower()))
            return Conflict(new { message = "Tên nhân vật đã tồn tại trong dự án." });
        await _context.SaveChangesAsync();
        
        return Updated(character);
    }

    public async Task<IActionResult> Delete([FromODataUri] int key)
    {
        var character = await _context.Characters.FindAsync(key);
        if (character == null) return NotFound();
        
        _context.Characters.Remove(character);
        await _context.SaveChangesAsync();
        
        return NoContent();
    }
}
