using Microsoft.AspNetCore.Mvc;
using MiniLibraryAPI.Entities;
using MiniLibraryAPI.Services;

namespace MiniLibraryAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookRequestController(IBookRequestService service) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<BookRequest>> AddBookRequestAsync([FromBody] BookRequest request)
    {
        if (request == null)
            return BadRequest("Request cannot be null.");

        var createdRequest = await service.AddBookRequestAsync(request);
        return Ok(createdRequest);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BookRequest>>> GetBookRequestsAsync()
    {
        var requests = await service.GetBookRequestsAsync();
        return Ok(requests);
    }
}