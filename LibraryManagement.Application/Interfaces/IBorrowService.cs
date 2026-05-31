using LibraryManagement.Application.DTOs;

namespace LibraryManagement.Application.Interfaces
{
    public interface IBorrowService
    {
        Task<IEnumerable<BorrowRecordDTO>> GetAllBorrowsAsync();
        Task<IEnumerable<BorrowRecordDTO>> GetUserBorrowsAsync(int userId);
        Task<IEnumerable<BorrowRecordDTO>> GetActiveBorrowsAsync();
        Task<BorrowRecordDTO?> GetBorrowByIdAsync(int id);
        Task BorrowBookAsync(int userId, int bookId);
        Task ReturnBookAsync(int borrowId);
        Task<(int Total, int Available, int Borrowed)> GetLibraryStatisticsAsync();
        Task<Dictionary<int, int>> GetBorrowsByUserAsync();
    }
}
