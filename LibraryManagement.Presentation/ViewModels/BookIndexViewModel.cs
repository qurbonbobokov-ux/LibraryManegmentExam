using LibraryManagement.Application.DTOs;

namespace LibraryManagement.Presentation.ViewModels
{
    public class BookIndexViewModel
    {
        public IEnumerable<BookDTO> Books { get; set; } = new List<BookDTO>();
        public IEnumerable<CategoryDTO> Categories { get; set; } = new List<CategoryDTO>();
        public IEnumerable<AuthorDTO> Authors { get; set; } = new List<AuthorDTO>();

        public string? SearchTitle { get; set; }
        public int? SelectedCategory { get; set; }
        public int? SelectedAuthor { get; set; }
        public bool AvailableOnly { get; set; }
        public string? SortBy { get; set; }

        public int CurrentPage { get; set; } = 1;
        public int TotalPages { get; set; }
        public int TotalCount { get; set; }
        public int PageSize { get; set; } = 8;
    }
}
