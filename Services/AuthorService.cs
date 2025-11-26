using Microsoft.EntityFrameworkCore;
using MiniLibraryAPI.Data;
using MiniLibraryAPI.Entities;

namespace MiniLibraryAPI.Services;

public class AuthorService(ApplicationDbContext context) : IAuthorService
{
    public async Task<Author> CreateAsync(Author author)
    {
        context.Authors.Add(author);
        await context.SaveChangesAsync();
        return author;
    }

    public async Task<IEnumerable<Author>> GetAllAsync()
    {
        return await context.Authors.ToListAsync();
    }

    public async Task<Author?> GetByIdAsync(long id)
    {
        return await context.Authors.FindAsync(id);
    }

    public async Task<Author?> UpdateAsync(long id, Author updated)
    {
        var author = await context.Authors.FindAsync(id);
        if (author == null) return null;

        author.FirstName = updated.FirstName;
        author.LastName  = updated.LastName;

        await context.SaveChangesAsync();
        return author;
    }

    public async Task<bool> DeleteAsync(long id)
    {
        var author = await context.Authors.FindAsync(id);
        if (author == null) return false;

        context.Authors.Remove(author);
        await context.SaveChangesAsync();
        return true;
    }
}