using Microsoft.EntityFrameworkCore;
using MiniLibraryAPI.Data;
using MiniLibraryAPI.Entities;

namespace MiniLibraryAPI.Services;

public class BookService(ApplicationDbContext context) : IBookService
{
    public async Task<Book> AddBookAsync(Book book)
    {
        context.Books.Add(book);
        await context.SaveChangesAsync();
        return book;
    }

    public async Task<IEnumerable<Book>> GetBooksAsync()
    {
        return await context.Books
            .Include(b => b.Author)
            .Include(b => b.Category)
            .ToListAsync();
    }

    public async Task<Book?> GetBookByIdAsync(long id)
    {
        return await context.Books
            .Include(b => b.Author)
            .Include(b => b.Category)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<Book?> UpdateBookAsync(long id, Book updated)
    {
        var book = await context.Books.FindAsync(id);
        if (book == null) return null;

        book.Name = updated.Name;
        book.Description = updated.Description;
        book.AuthorId = updated.AuthorId;
        book.CategoryId = updated.CategoryId;

        await context.SaveChangesAsync();
        return book;
    }

    public async Task<bool> DeleteBookAsync(long id)
    {
        var book = await context.Books.FindAsync(id);
        if (book == null) return false;

        context.Books.Remove(book);
        await context.SaveChangesAsync();
        return true;
    }
}