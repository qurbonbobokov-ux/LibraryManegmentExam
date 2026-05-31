using LibraryManagement.Application.DTOs;

namespace LibraryManagement.Presentation.ViewModels
{
    public class StatisticsViewModel
    {
        public int TotalBooks { get; set; }
        public int AvailableBooks { get; set; }
        public int BorrowedBooks { get; set; }
        public int TotalUsers { get; set; }
        public int ActiveBorrows { get; set; }
        public List<BookDTO> Books { get; set; } = new List<BookDTO>();
    }
}
