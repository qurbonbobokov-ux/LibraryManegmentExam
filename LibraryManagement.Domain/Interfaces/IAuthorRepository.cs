using LibraryManagement.Domain.Entities;

namespace LibraryManagement.Domain.Interfaces
{
    public interface IAuthorRepository : IRepository<Author>
    {
        Task<Author?> GetByNameAsync(string name);
        Task<IEnumerable<Author>> SearchAsync(string name);
    }
}
