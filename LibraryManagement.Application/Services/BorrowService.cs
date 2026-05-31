using LibraryManagement.Application.DTOs;
using LibraryManagement.Application.Interfaces;
using LibraryManagement.Domain.Entities;
using LibraryManagement.Domain.Interfaces;

namespace LibraryManagement.Application.Services
{
    public class BorrowService : IBorrowService
    {
        private readonly IUnitOfWork _unitOfWork;

        public BorrowService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<BorrowRecordDTO>> GetAllBorrowsAsync()
        {
            var borrows = await _unitOfWork.BorrowRecords.GetAllAsync();
            return borrows.Select(b => MapToDTO(b)).ToList();
        }

        public async Task<IEnumerable<BorrowRecordDTO>> GetUserBorrowsAsync(int userId)
        {
            var borrows = await _unitOfWork.BorrowRecords.GetByUserIdAsync(userId);
            return borrows.Select(b => MapToDTO(b)).ToList();
        }

        public async Task<IEnumerable<BorrowRecordDTO>> GetActiveBorrowsAsync()
        {
            var borrows = await _unitOfWork.BorrowRecords.GetActiveBorrowsAsync();
            return borrows.Select(b => MapToDTO(b)).ToList();
        }

        public async Task<BorrowRecordDTO?> GetBorrowByIdAsync(int id)
        {
            var borrow = await _unitOfWork.BorrowRecords.GetByIdAsync(id);
            return borrow != null ? MapToDTO(borrow) : null;
        }

        public async Task BorrowBookAsync(int userId, int bookId)
        {
            var book = await _unitOfWork.Books.GetByIdAsync(bookId);
            if (book == null) throw new Exception("Book not found");

            if (book.AvailableCopies <= 0)
                throw new Exception("Book is not available for borrowing");

            var existingBorrow = await _unitOfWork.BorrowRecords
                .GetActiveBorrowByBookAndUserAsync(bookId, userId);
            if (existingBorrow != null)
                throw new Exception("User already has this book borrowed");

            var borrowRecord = new BorrowRecord
            {
                UserId = userId,
                BookId = bookId,
                BorrowDate = DateTime.UtcNow,
                Status = "Borrowed"
            };

            book.AvailableCopies--;
            await _unitOfWork.BorrowRecords.AddAsync(borrowRecord);
            await _unitOfWork.Books.UpdateAsync(book);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task ReturnBookAsync(int borrowId)
        {
            var borrowRecord = await _unitOfWork.BorrowRecords.GetByIdAsync(borrowId);
            if (borrowRecord == null) throw new Exception("Borrow record not found");

            if (borrowRecord.ReturnDate != null)
                throw new Exception("Book has already been returned");

            borrowRecord.ReturnDate = DateTime.UtcNow;
            borrowRecord.Status = "Returned";

            var book = await _unitOfWork.Books.GetByIdAsync(borrowRecord.BookId);
            if (book != null)
            {
                book.AvailableCopies++;
                await _unitOfWork.Books.UpdateAsync(book);
            }

            await _unitOfWork.BorrowRecords.UpdateAsync(borrowRecord);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<(int Total, int Available, int Borrowed)> GetLibraryStatisticsAsync()
        {
            var books = await _unitOfWork.Books.GetAllAsync();
            int total = books.Count();
            int available = books.Sum(b => b.AvailableCopies);
            int borrowed = books.Sum(b => b.TotalCopies - b.AvailableCopies);

            return (total, available, borrowed);
        }

        public async Task<Dictionary<int, int>> GetBorrowsByUserAsync()
        {
            var borrows = await _unitOfWork.BorrowRecords.GetActiveBorrowsAsync();
            return borrows
                .GroupBy(b => b.UserId)
                .ToDictionary(g => g.Key, g => g.Count());
        }

        private BorrowRecordDTO MapToDTO(BorrowRecord borrow)
        {
            return new BorrowRecordDTO
            {
                Id = borrow.Id,
                UserId = borrow.UserId,
                UserName = borrow.User?.UserName ?? "Unknown",
                BookId = borrow.BookId,
                BookTitle = borrow.Book?.Title ?? "Unknown",
                BorrowDate = borrow.BorrowDate,
                ReturnDate = borrow.ReturnDate,
                Status = borrow.Status
            };
        }
    }
}
