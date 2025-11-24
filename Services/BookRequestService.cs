using Microsoft.EntityFrameworkCore;
using MiniLibraryAPI.Data;
using MiniLibraryAPI.Entities;

namespace MiniLibraryAPI.Services;

public class BookRequestService(ApplicationDbContext context) : IBookRequestService
{
    public async Task<BookRequest> AddBookRequestAsync(BookRequest request)
    {
        context.BookRequests.Add(request);
        await context.SaveChangesAsync();
        return request;
    }

    public async Task<IEnumerable<BookRequest>> GetBookRequestsAsync()
    {
        return await context.BookRequests
            .Include(r => r.Category)
            .ToListAsync();
    }
}