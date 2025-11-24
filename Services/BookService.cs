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
    
    public async Task<IEnumerable<Book>> GetBookAsync()
    {
        return await context.Books
            .Include(b => b.Author)  
            .Include(b => b.Category)
            .ToListAsync();
    }
}