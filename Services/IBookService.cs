using MiniLibraryAPI.Entities;

namespace MiniLibraryAPI.Services;

public interface IBookService
{
    Task<Book> AddBookAsync(Book book);
    Task<IEnumerable<Book>> GetBookAsync();
}