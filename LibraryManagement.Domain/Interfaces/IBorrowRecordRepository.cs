using LibraryManagement.Domain.Entities;

namespace LibraryManagement.Domain.Interfaces
{
    public interface IBorrowRecordRepository : IRepository<BorrowRecord>
    {
        Task<IEnumerable<BorrowRecord>> GetByUserIdAsync(int userId);
        Task<IEnumerable<BorrowRecord>> GetByBookIdAsync(int bookId);
        Task<IEnumerable<BorrowRecord>> GetActiveBorrowsAsync();
        Task<BorrowRecord?> GetActiveBorrowByBookAndUserAsync(int bookId, int userId);
    }
}
