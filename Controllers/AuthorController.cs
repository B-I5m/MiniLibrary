namespace MiniLibraryAPI.Controllers;

using Microsoft.AspNetCore.Mvc;
using MiniLibraryAPI.Entities;
using MiniLibraryAPI.Services;

[ApiController]
[Route("api/[controller]")]
public class AuthorController(IAuthorService service) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<Author>> AddAuthorAsync([FromBody] Author author)
    {
        var createdAuthor = await service.AddAuthorAsync(author);
        return Ok(createdAuthor);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Author>>> GetAuthorsAsync()
    {
        var authors = await service.GetAuthorAsync();
        return Ok(authors);
    }
}