using LibraryManagement.Application.DTOs;

namespace LibraryManagement.Application.Interfaces
{
    public interface IAuthorService
    {
        Task<IEnumerable<AuthorDTO>> GetAllAuthorsAsync();
        Task<AuthorDTO?> GetAuthorByIdAsync(int id);
        Task<IEnumerable<AuthorDTO>> SearchAuthorsAsync(string name);
        Task CreateAuthorAsync(AuthorDTO authorDTO);
        Task UpdateAuthorAsync(int id, AuthorDTO authorDTO);
        Task DeleteAuthorAsync(int id);
    }
}
