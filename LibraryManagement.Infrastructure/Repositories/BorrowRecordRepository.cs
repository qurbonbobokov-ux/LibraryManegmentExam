using Microsoft.EntityFrameworkCore;
using LibraryManagement.Domain.Entities;
using LibraryManagement.Domain.Interfaces;
using LibraryManagement.Infrastructure.Data;

namespace LibraryManagement.Infrastructure.Repositories
{
    public class BorrowRecordRepository : Repository<BorrowRecord>, IBorrowRecordRepository
    {
        public BorrowRecordRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<BorrowRecord>> GetByUserIdAsync(int userId)
        {
            return await _dbSet
                .Where(br => br.UserId == userId)
                .Include(br => br.Book)
                .Include(br => br.User)
                .ToListAsync();
        }

        public async Task<IEnumerable<BorrowRecord>> GetByBookIdAsync(int bookId)
        {
            return await _dbSet
                .Where(br => br.BookId == bookId)
                .Include(br => br.Book)
                .Include(br => br.User)
                .ToListAsync();
        }

        public async Task<IEnumerable<BorrowRecord>> GetActiveBorrowsAsync()
        {
            return await _dbSet
                .Where(br => br.ReturnDate == null)
                .Include(br => br.Book)
                .Include(br => br.User)
                .ToListAsync();
        }

        public async Task<BorrowRecord?> GetActiveBorrowByBookAndUserAsync(int bookId, int userId)
        {
            return await _dbSet
                .FirstOrDefaultAsync(br => br.BookId == bookId && br.UserId == userId && br.ReturnDate == null);
        }

        public override async Task<BorrowRecord?> GetByIdAsync(int id)
        {
            return await _dbSet
                .Include(br => br.Book)
                .Include(br => br.User)
                .FirstOrDefaultAsync(br => br.Id == id);
        }

        public override async Task<IEnumerable<BorrowRecord>> GetAllAsync()
        {
            return await _dbSet
                .Include(br => br.Book)
                .Include(br => br.User)
                .ToListAsync();
        }
    }
}
