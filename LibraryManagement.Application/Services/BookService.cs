using LibraryManagement.Application.DTOs;
using LibraryManagement.Application.Interfaces;
using LibraryManagement.Application.Models;
using LibraryManagement.Domain.Entities;
using LibraryManagement.Domain.Interfaces;

namespace LibraryManagement.Application.Services
{
    public class BookService : IBookService
    {
        private readonly IUnitOfWork _unitOfWork;

        public BookService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<BookDTO>> GetAllBooksAsync()
        {
            var books = await _unitOfWork.Books.GetAllAsync();
            return books.Select(b => MapToDTO(b)).ToList();
        }

        public async Task<BookDTO?> GetBookByIdAsync(int id)
        {
            var book = await _unitOfWork.Books.GetByIdAsync(id);
            return book != null ? MapToDTO(book) : null;
        }

        public async Task<IEnumerable<BookDTO>> SearchBooksAsync(string title, int? categoryId)
        {
            var books = await _unitOfWork.Books.SearchAsync(title, categoryId);
            return books.Select(b => MapToDTO(b)).ToList();
        }

        public async Task<IEnumerable<BookDTO>> GetAvailableBooksAsync()
        {
            var books = await _unitOfWork.Books.GetAvailableBooksAsync();
            return books.Select(b => MapToDTO(b)).ToList();
        }

        public async Task<PagedResult<BookDTO>> SearchBooksPagedAsync(string? title, int? categoryId, int? authorId, bool? availableOnly, string? sortBy, int page, int pageSize)
        {
            var (items, totalCount) = await _unitOfWork.Books.SearchPagedAsync(title, categoryId, authorId, availableOnly, sortBy, page, pageSize);
            return new PagedResult<BookDTO>
            {
                Items = items.Select(b => MapToDTO(b)).ToList(),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task CreateBookAsync(CreateBookDTO createBookDTO)
        {
            var book = new Book
            {
                Title = createBookDTO.Title,
                ISBN = createBookDTO.ISBN,
                AuthorId = createBookDTO.AuthorId,
                CategoryId = createBookDTO.CategoryId,
                Description = createBookDTO.Description,
                TotalCopies = createBookDTO.TotalCopies,
                AvailableCopies = createBookDTO.TotalCopies,
                PublishedDate = createBookDTO.PublishedDate,
                CoverImagePath = createBookDTO.CoverImagePath
            };

            await _unitOfWork.Books.AddAsync(book);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task UpdateBookAsync(int id, CreateBookDTO updateBookDTO)
        {
            var book = await _unitOfWork.Books.GetByIdAsync(id);
            if (book == null) throw new Exception("Book not found");

            book.Title = updateBookDTO.Title;
            book.ISBN = updateBookDTO.ISBN;
            book.AuthorId = updateBookDTO.AuthorId;
            book.CategoryId = updateBookDTO.CategoryId;
            book.Description = updateBookDTO.Description;
            book.TotalCopies = updateBookDTO.TotalCopies;
            book.PublishedDate = updateBookDTO.PublishedDate;
            book.CoverImagePath = updateBookDTO.CoverImagePath;

            await _unitOfWork.Books.UpdateAsync(book);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteBookAsync(int id)
        {
            var book = await _unitOfWork.Books.GetByIdAsync(id);
            if (book == null) throw new Exception("Book not found");

            await _unitOfWork.Books.DeleteAsync(book);
            await _unitOfWork.SaveChangesAsync();
        }

        private BookDTO MapToDTO(Book book)
        {
            return new BookDTO
            {
                Id = book.Id,
                Title = book.Title,
                ISBN = book.ISBN,
                AuthorId = book.AuthorId,
                AuthorName = book.Author?.Name ?? "Unknown",
                CategoryId = book.CategoryId,
                CategoryName = book.Category?.Name ?? "Unknown",
                Description = book.Description,
                TotalCopies = book.TotalCopies,
                AvailableCopies = book.AvailableCopies,
                PublishedDate = book.PublishedDate,
                CoverImagePath = book.CoverImagePath,
                BookUrl = book.BookUrl,
                CreatedAt = book.CreatedAt
            };
        }
    }
}
