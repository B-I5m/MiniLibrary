using MiniLibraryAPI.Entities;

namespace MiniLibraryAPI.Services;

public interface IBookService
{
    Task<Book> AddBookAsync(Book book);
    Task<IEnumerable<Book>> GetBooksAsync();
    Task<Book?> GetBookByIdAsync(long id);
    Task<Book?> UpdateBookAsync(long id, Book book);
    Task<bool> DeleteBookAsync(long id);
}