using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using LibraryManagement.Application.Interfaces;
using LibraryManagement.Presentation.ViewModels;

namespace LibraryManagement.Presentation.Controllers
{
    public class HomeController : Controller
    {
        private readonly IBorrowService _borrowService;
        private readonly IBookService _bookService;

        public HomeController(IBorrowService borrowService, IBookService bookService)
        {
            _borrowService = borrowService;
            _bookService = bookService;
        }

        public async Task<IActionResult> Index()
        {
            var stats = await _borrowService.GetLibraryStatisticsAsync();
            var activeBorrows = await _borrowService.GetActiveBorrowsAsync();
            var allBooks = await _bookService.GetAllBooksAsync();

            var viewModel = new StatisticsViewModel
            {
                TotalBooks = stats.Total,
                AvailableBooks = stats.Available,
                BorrowedBooks = stats.Borrowed,
                ActiveBorrows = activeBorrows.Count(),
                Books = allBooks.ToList()
            };

            return View(viewModel);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
