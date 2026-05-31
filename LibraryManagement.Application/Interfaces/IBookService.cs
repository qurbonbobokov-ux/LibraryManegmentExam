using LibraryManagement.Application.DTOs;
using LibraryManagement.Application.Models;

namespace LibraryManagement.Application.Interfaces
{
    public interface IBookService
    {
        Task<IEnumerable<BookDTO>> GetAllBooksAsync();
        Task<BookDTO?> GetBookByIdAsync(int id);
        Task<IEnumerable<BookDTO>> SearchBooksAsync(string title, int? categoryId);
        Task<IEnumerable<BookDTO>> GetAvailableBooksAsync();
        Task<PagedResult<BookDTO>> SearchBooksPagedAsync(string? title, int? categoryId, int? authorId, bool? availableOnly, string? sortBy, int page, int pageSize);
        Task CreateBookAsync(CreateBookDTO createBookDTO);
        Task UpdateBookAsync(int id, CreateBookDTO updateBookDTO);
        Task DeleteBookAsync(int id);
    }
}
