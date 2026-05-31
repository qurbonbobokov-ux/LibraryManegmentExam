using LibraryManagement.Domain.Entities;

namespace LibraryManagement.Domain.Interfaces
{
    public interface IBookRepository : IRepository<Book>
    {
        Task<IEnumerable<Book>> GetByTitleAsync(string title);
        Task<IEnumerable<Book>> GetByCategoryAsync(int categoryId);
        Task<Book?> GetByISBNAsync(string isbn);
        Task<IEnumerable<Book>> GetAvailableBooksAsync();
        Task<IEnumerable<Book>> SearchAsync(string title, int? categoryId);
        Task<(IEnumerable<Book> Items, int TotalCount)> SearchPagedAsync(string? title, int? categoryId, int? authorId, bool? availableOnly, string? sortBy, int page, int pageSize);
    }
}
