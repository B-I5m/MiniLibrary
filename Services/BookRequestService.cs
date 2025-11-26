using Microsoft.EntityFrameworkCore;
using MiniLibraryAPI.Data;
using MiniLibraryAPI.Entities;

namespace MiniLibraryAPI.Services;

public class BookRequestService(ApplicationDbContext context) : IBookRequestService
{
    public async Task<BookRequest> CreateAsync(BookRequest request)
    {
        context.BookRequests.Add(request);
        await context.SaveChangesAsync();
        return request;
    }

    public async Task<IEnumerable<BookRequest>> GetAllAsync()
    {
        return await context.BookRequests
            .Include(br => br.Category)
            .ToListAsync();
    }

    public async Task<BookRequest?> GetByIdAsync(int id)
    {
        return await context.BookRequests
            .Include(br => br.Category)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<BookRequest?> UpdateAsync(int id, BookRequest request)
    {
        var existing = await context.BookRequests.FindAsync(id);
        if (existing == null) return null;

        existing.Title = request.Title;
        existing.Description = request.Description;
        existing.CategoryId = request.CategoryId;

        await context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var request = await context.BookRequests.FindAsync(id);
        if (request == null) return false;

        context.BookRequests.Remove(request);
        await context.SaveChangesAsync();
        return true;
    }
}