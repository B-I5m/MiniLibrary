using Microsoft.EntityFrameworkCore;
using MiniLibraryAPI.Data;
using MiniLibraryAPI.Entities;

namespace MiniLibraryAPI.Services;

public class AuthorService(ApplicationDbContext context) : IAuthorService
{
    public async Task<Author> AddAuthorAsync(Author author)
    {
        context.Authors.Add(author);
        await context.SaveChangesAsync();
        return author;
    }

    public async Task<IEnumerable<Author>> GetAuthorAsync()
    {
        return await context.Authors
            .Include(a => a.FirstName)
            .ToListAsync();
    }
}