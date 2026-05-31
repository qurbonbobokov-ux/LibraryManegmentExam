namespace LibraryManagement.Domain.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IBookRepository Books { get; }
        IAuthorRepository Authors { get; }
        ICategoryRepository Categories { get; }
        IBorrowRecordRepository BorrowRecords { get; }

        Task SaveChangesAsync();
    }
}
