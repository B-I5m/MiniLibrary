using Microsoft.AspNetCore.Mvc;
using MiniLibraryAPI.Entities;
using MiniLibraryAPI.Services;

namespace MiniLibraryAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookController(IBookService service) : ControllerBase
{
    
    [HttpPost]
    public async Task<ActionResult<Book>> AddBookAsync([FromBody] Book book)
    {
        if (book == null)
            return BadRequest("Book cannot be null.");

        var createdBook = await service.AddBookAsync(book);
        return CreatedAtAction(nameof(GetBookByIdAsync), new { id = createdBook.Id }, createdBook);
    }

 
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Book>>> GetBooksAsync()
    {
        var books = await service.GetBooksAsync();
        return Ok(books);
    }

    
    [HttpGet("{id:long}")]
    public async Task<ActionResult<Book>> GetBookByIdAsync(long id)
    {
        var book = await service.GetBookByIdAsync(id);
        if (book == null)
            return NotFound();

        return Ok(book);
    }

  
    [HttpPut("{id:long}")]
    public async Task<ActionResult<Book>> UpdateBookAsync(long id, [FromBody] Book book)
    {
        var updated = await service.UpdateBookAsync(id, book);
        if (updated == null)
            return NotFound();

        return Ok(updated);
    }

    
    [HttpDelete("{id:long}")]
    public async Task<IActionResult> DeleteBookAsync(long id)
    {
        var deleted = await service.DeleteBookAsync(id);
        if (!deleted)
            return NotFound();

        return NoContent();
    }
}