using Microsoft.AspNetCore.Mvc;
using MiniLibraryAPI.Entities;
using MiniLibraryAPI.Services;

namespace MiniLibraryAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookRequestController(IBookRequestService service) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<BookRequest>> CreateAsync([FromBody] BookRequest request)
    {
        var created = await service.CreateAsync(request);
        return CreatedAtAction(nameof(GetByIdAsync), new { id = created.Id }, created);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BookRequest>>> GetAllAsync()
    {
        var items = await service.GetAllAsync();
        return Ok(items);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<BookRequest>> GetByIdAsync(int id)
    {
        var item = await service.GetByIdAsync(id);
        if (item == null) return NotFound();

        return Ok(item);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<BookRequest>> UpdateAsync(int id, [FromBody] BookRequest request)
    {
        var updated = await service.UpdateAsync(id, request);
        if (updated == null) return NotFound();

        return Ok(updated);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteAsync(int id)
    {
        var deleted = await service.DeleteAsync(id);
        if (!deleted) return NotFound();

        return NoContent();
    }
}