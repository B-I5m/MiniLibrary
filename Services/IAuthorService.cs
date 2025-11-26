using MiniLibraryAPI.Entities;

namespace MiniLibraryAPI.Services;

public interface IAuthorService
{
    Task<Author> CreateAsync(Author author);
    Task<IEnumerable<Author>> GetAllAsync();
    Task<Author?> GetByIdAsync(long id);
    Task<Author?> UpdateAsync(long id, Author author);
    Task<bool> DeleteAsync(long id);
}