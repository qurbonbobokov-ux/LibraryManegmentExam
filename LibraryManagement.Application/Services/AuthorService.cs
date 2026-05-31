using LibraryManagement.Application.DTOs;
using LibraryManagement.Application.Interfaces;
using LibraryManagement.Domain.Entities;
using LibraryManagement.Domain.Interfaces;

namespace LibraryManagement.Application.Services
{
    public class AuthorService : IAuthorService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AuthorService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<AuthorDTO>> GetAllAuthorsAsync()
        {
            var authors = await _unitOfWork.Authors.GetAllAsync();
            return authors.Select(a => MapToDTO(a)).ToList();
        }

        public async Task<AuthorDTO?> GetAuthorByIdAsync(int id)
        {
            var author = await _unitOfWork.Authors.GetByIdAsync(id);
            return author != null ? MapToDTO(author) : null;
        }

        public async Task<IEnumerable<AuthorDTO>> SearchAuthorsAsync(string name)
        {
            var authors = await _unitOfWork.Authors.SearchAsync(name);
            return authors.Select(a => MapToDTO(a)).ToList();
        }

        public async Task CreateAuthorAsync(AuthorDTO authorDTO)
        {
            var author = new Author
            {
                Name = authorDTO.Name,
                Email = authorDTO.Email,
                Phone = authorDTO.Phone
            };

            await _unitOfWork.Authors.AddAsync(author);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task UpdateAuthorAsync(int id, AuthorDTO authorDTO)
        {
            var author = await _unitOfWork.Authors.GetByIdAsync(id);
            if (author == null) throw new Exception("Author not found");

            author.Name = authorDTO.Name;
            author.Email = authorDTO.Email;
            author.Phone = authorDTO.Phone;

            await _unitOfWork.Authors.UpdateAsync(author);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteAuthorAsync(int id)
        {
            var author = await _unitOfWork.Authors.GetByIdAsync(id);
            if (author == null) throw new Exception("Author not found");

            await _unitOfWork.Authors.DeleteAsync(author);
            await _unitOfWork.SaveChangesAsync();
        }

        private AuthorDTO MapToDTO(Author author)
        {
            return new AuthorDTO
            {
                Id = author.Id,
                Name = author.Name,
                Email = author.Email,
                Phone = author.Phone,
                CreatedAt = author.CreatedAt
            };
        }
    }
}
