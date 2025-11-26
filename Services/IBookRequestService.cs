using MiniLibraryAPI.Entities;

namespace MiniLibraryAPI.Services;

public interface IBookRequestService
{
    Task<BookRequest> CreateAsync(BookRequest request);
    Task<IEnumerable<BookRequest>> GetAllAsync();
    Task<BookRequest?> GetByIdAsync(int id);
    Task<BookRequest?> UpdateAsync(int id, BookRequest request);
    Task<bool> DeleteAsync(int id);
}