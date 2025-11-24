namespace MiniLibraryAPI.Controllers;

using Microsoft.AspNetCore.Mvc;
using MiniLibraryAPI.Entities;
using MiniLibraryAPI.Services;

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
        return Ok(createdBook);
    }
    
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Book>>> GetBooksAsync()
    {
        var books = await service.GetBookAsync();
        return Ok(books);
    }
}