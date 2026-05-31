using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using LibraryManagement.Application.DTOs;
using LibraryManagement.Application.Interfaces;
using LibraryManagement.Presentation.ViewModels;

namespace LibraryManagement.Presentation.Controllers
{
    public class BooksController : Controller
    {
        private readonly IBookService _bookService;
        private readonly ICategoryService _categoryService;
        private readonly IAuthorService _authorService;
        private readonly IBorrowService _borrowService;
        private readonly IWebHostEnvironment _env;

        public BooksController(IBookService bookService, ICategoryService categoryService,
            IAuthorService authorService, IBorrowService borrowService, IWebHostEnvironment env)
        {
            _bookService = bookService;
            _categoryService = categoryService;
            _authorService = authorService;
            _borrowService = borrowService;
            _env = env;
        }

        public async Task<IActionResult> Index(string? search, int? categoryId, int? authorId, bool availableOnly, string? sortBy, int page = 1)
        {
            int pageSize = 8;
            var result = await _bookService.SearchBooksPagedAsync(search, categoryId, authorId, availableOnly, sortBy, page, pageSize);
            var categories = await _categoryService.GetAllCategoriesAsync();
            var authors = await _authorService.GetAllAuthorsAsync();

            var viewModel = new BookIndexViewModel
            {
                Books = result.Items,
                Categories = categories,
                Authors = authors,
                SearchTitle = search,
                SelectedCategory = categoryId,
                SelectedAuthor = authorId,
                AvailableOnly = availableOnly,
                SortBy = sortBy,
                CurrentPage = page,
                TotalPages = result.TotalPages,
                TotalCount = result.TotalCount,
                PageSize = pageSize
            };

            return View(viewModel);
        }

        public async Task<IActionResult> Details(int id)
        {
            var book = await _bookService.GetBookByIdAsync(id);
            if (book == null) return NotFound();
            return View(book);
        }

        public async Task<IActionResult> Read(int id)
        {
            var book = await _bookService.GetBookByIdAsync(id);
            if (book == null) return NotFound();
            return View(book);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Borrow(int bookId)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");

            try
            {
                await _borrowService.BorrowBookAsync(userId, bookId);
                return RedirectToAction("MyBooks");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return RedirectToAction("Details", new { id = bookId });
            }
        }

        [Authorize]
        public async Task<IActionResult> MyBooks()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
            var borrows = await _borrowService.GetUserBorrowsAsync(userId);
            return View(borrows);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Return(int borrowId)
        {
            try
            {
                await _borrowService.ReturnBookAsync(borrowId);
                return RedirectToAction("MyBooks");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return RedirectToAction("MyBooks");
            }
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create()
        {
            var categories = await _categoryService.GetAllCategoriesAsync();
            var authors = await _authorService.GetAllAuthorsAsync();
            ViewBag.Categories = categories;
            ViewBag.Authors = authors;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(CreateBookDTO model, IFormFile? coverImage)
        {
            if (!ModelState.IsValid)
            {
                var categories = await _categoryService.GetAllCategoriesAsync();
                var authors = await _authorService.GetAllAuthorsAsync();
                ViewBag.Categories = categories;
                ViewBag.Authors = authors;
                return View(model);
            }

            try
            {
                // Check if ISBN already exists
                var existingBooks = await _bookService.GetAllBooksAsync();
                if (existingBooks.Any(b => b.ISBN == model.ISBN))
                {
                    ModelState.AddModelError("ISBN", "A book with this ISBN already exists");
                    var categories = await _categoryService.GetAllCategoriesAsync();
                    var authors = await _authorService.GetAllAuthorsAsync();
                    ViewBag.Categories = categories;
                    ViewBag.Authors = authors;
                    return View(model);
                }

                // Check if author and category exist
                var author = await _authorService.GetAuthorByIdAsync(model.AuthorId);
                var category = await _categoryService.GetCategoryByIdAsync(model.CategoryId);

                if (author == null)
                {
                    ModelState.AddModelError("AuthorId", "Selected author does not exist");
                }

                if (category == null)
                {
                    ModelState.AddModelError("CategoryId", "Selected category does not exist");
                }

                if (!ModelState.IsValid)
                {
                    var categories = await _categoryService.GetAllCategoriesAsync();
                    var authors = await _authorService.GetAllAuthorsAsync();
                    ViewBag.Categories = categories;
                    ViewBag.Authors = authors;
                    return View(model);
                }

                model.CoverImagePath = await SaveCoverImageAsync(coverImage);
                await _bookService.CreateBookAsync(model);
                TempData["Success"] = "Book added successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error saving book: {ex.Message}");
                var categories = await _categoryService.GetAllCategoriesAsync();
                var authors = await _authorService.GetAllAuthorsAsync();
                ViewBag.Categories = categories;
                ViewBag.Authors = authors;
                return View(model);
            }
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var book = await _bookService.GetBookByIdAsync(id);
            if (book == null) return NotFound();

            var createModel = new CreateBookDTO
            {
                Title = book.Title,
                ISBN = book.ISBN,
                AuthorId = book.AuthorId,
                CategoryId = book.CategoryId,
                Description = book.Description,
                TotalCopies = book.TotalCopies,
                PublishedDate = book.PublishedDate
            };

            var categories = await _categoryService.GetAllCategoriesAsync();
            var authors = await _authorService.GetAllAuthorsAsync();
            ViewBag.Categories = categories;
            ViewBag.Authors = authors;
            ViewBag.BookId = id;
            return View(createModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, CreateBookDTO model, IFormFile? coverImage)
        {
            try
            {
                var existing = await _bookService.GetBookByIdAsync(id);
                if (existing == null) return NotFound();

                model.CoverImagePath = coverImage != null
                    ? await SaveCoverImageAsync(coverImage)
                    : existing.CoverImagePath;

                await _bookService.UpdateBookAsync(id, model);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                var categories = await _categoryService.GetAllCategoriesAsync();
                var authors = await _authorService.GetAllAuthorsAsync();
                ViewBag.Categories = categories;
                ViewBag.Authors = authors;
                ViewBag.BookId = id;
                return View(model);
            }
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var book = await _bookService.GetBookByIdAsync(id);
            if (book == null) return NotFound();
            return View(book);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _bookService.DeleteBookAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return RedirectToAction(nameof(Delete), new { id });
            }
        }

        private async Task<string?> SaveCoverImageAsync(IFormFile? file)
        {
            if (file == null || file.Length == 0) return null;
            var folder = Path.Combine(_env.WebRootPath, "images", "books");
            Directory.CreateDirectory(folder);
            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var fullPath = Path.Combine(folder, fileName);
            await using var stream = new FileStream(fullPath, FileMode.Create);
            await file.CopyToAsync(stream);
            return $"/images/books/{fileName}";
        }
    }
}
