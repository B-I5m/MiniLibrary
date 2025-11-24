using MiniLibraryAPI.Entities;

namespace MiniLibraryAPI.Services;

public interface IBookRequestService
{
    Task<BookRequest> AddBookRequestAsync(BookRequest request);
    Task<IEnumerable<BookRequest>> GetBookRequestsAsync();
}
