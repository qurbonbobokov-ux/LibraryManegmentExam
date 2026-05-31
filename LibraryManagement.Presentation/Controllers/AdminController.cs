using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using LibraryManagement.Application.DTOs;
using LibraryManagement.Application.Interfaces;

namespace LibraryManagement.Presentation.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IAuthorService _authorService;
        private readonly ICategoryService _categoryService;
        private readonly IBorrowService _borrowService;

        public AdminController(IAuthorService authorService, ICategoryService categoryService, IBorrowService borrowService)
        {
            _authorService = authorService;
            _categoryService = categoryService;
            _borrowService = borrowService;
        }

        public async Task<IActionResult> Statistics()
        {
            var stats = await _borrowService.GetLibraryStatisticsAsync();
            var activeBorrows = await _borrowService.GetActiveBorrowsAsync();

            ViewBag.TotalBooks = stats.Total;
            ViewBag.AvailableBooks = stats.Available;
            ViewBag.BorrowedBooks = stats.Borrowed;
            ViewBag.ActiveBorrows = activeBorrows.Count();

            return View();
        }

        public async Task<IActionResult> Authors()
        {
            var authors = await _authorService.GetAllAuthorsAsync();
            return View(authors);
        }

        public IActionResult CreateAuthor()
        {
return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateAuthor(AuthorDTO model)
        {

            try
            {
                await _authorService.CreateAuthorAsync(model);
                return RedirectToAction(nameof(Authors));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(model);
            }
        }

        public async Task<IActionResult> EditAuthor(int id)
        {
            var author = await _authorService.GetAuthorByIdAsync(id);
            if (author == null) return NotFound();
            return View(author);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditAuthor(int id, AuthorDTO model)
        {

            try
            {
                await _authorService.UpdateAuthorAsync(id, model);
                return RedirectToAction(nameof(Authors));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(model);
            }
        }

        public async Task<IActionResult> DeleteAuthor(int id)
        {
            var author = await _authorService.GetAuthorByIdAsync(id);
            if (author == null) return NotFound();
            return View(author);
        }

        [HttpPost, ActionName("DeleteAuthor")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteAuthorConfirmed(int id)
        {

            try
            {
                await _authorService.DeleteAuthorAsync(id);
                return RedirectToAction(nameof(Authors));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return RedirectToAction(nameof(DeleteAuthor), new { id });
            }
        }

        public async Task<IActionResult> Categories()
        {
            var categories = await _categoryService.GetAllCategoriesAsync();
            return View(categories);
        }

        public IActionResult CreateCategory()
        {
return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCategory(CategoryDTO model)
        {

            try
            {
                await _categoryService.CreateCategoryAsync(model);
                return RedirectToAction(nameof(Categories));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(model);
            }
        }

        public async Task<IActionResult> EditCategory(int id)
        {
            var category = await _categoryService.GetCategoryByIdAsync(id);
            if (category == null) return NotFound();
            return View(category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditCategory(int id, CategoryDTO model)
        {

            try
            {
                await _categoryService.UpdateCategoryAsync(id, model);
                return RedirectToAction(nameof(Categories));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(model);
            }
        }

        public async Task<IActionResult> DeleteCategory(int id)
        {
            var category = await _categoryService.GetCategoryByIdAsync(id);
            if (category == null) return NotFound();
            return View(category);
        }

        [HttpPost, ActionName("DeleteCategory")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCategoryConfirmed(int id)
        {

            try
            {
                await _categoryService.DeleteCategoryAsync(id);
                return RedirectToAction(nameof(Categories));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return RedirectToAction(nameof(DeleteCategory), new { id });
            }
        }

        public async Task<IActionResult> AllBorrows()
        {
            var borrows = await _borrowService.GetAllBorrowsAsync();
            return View(borrows);
        }
    }
}
