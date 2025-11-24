using MiniLibraryAPI.Entities;

namespace MiniLibraryAPI.Services;

public interface IAuthorService
{
    Task<Author> AddAuthorAsync(Author author);
    Task<IEnumerable<Author>> GetAuthorAsync();   
}