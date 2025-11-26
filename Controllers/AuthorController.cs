using Microsoft.AspNetCore.Mvc;
using MiniLibraryAPI.Entities;
using MiniLibraryAPI.Services;

namespace MiniLibraryAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthorController(IAuthorService service) : ControllerBase
{

    [HttpPost]
    public async Task<ActionResult<Author>> CreateAsync([FromBody] Author author)
    {
        var created = await service.CreateAsync(author);
        return CreatedAtAction(nameof(GetByIdAsync), new { id = created.Id }, created);
    }


    [HttpGet]
    public async Task<ActionResult<IEnumerable<Author>>> GetAllAsync()
    {
        var authors = await service.GetAllAsync();
        return Ok(authors);
    }


    [HttpGet("{id:long}")]
    public async Task<ActionResult<Author>> GetByIdAsync(long id)
    {
        var author = await service.GetByIdAsync(id);
        if (author == null) return NotFound();

        return Ok(author);
    }


    [HttpPut("{id:long}")]
    public async Task<ActionResult<Author>> UpdateAsync(long id, [FromBody] Author author)
    {
        var updated = await service.UpdateAsync(id, author);
        if (updated == null) return NotFound();

        return Ok(updated);
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> DeleteAsync(long id)
    {
        var deleted = await service.DeleteAsync(id);
        if (!deleted) return NotFound();

        return NoContent();
    }
}