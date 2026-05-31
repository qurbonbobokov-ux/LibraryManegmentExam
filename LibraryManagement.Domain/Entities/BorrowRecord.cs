namespace LibraryManagement.Domain.Entities
{
    public class BorrowRecord
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int BookId { get; set; }
        public DateTime BorrowDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public string Status { get; set; } = "Borrowed";

        public AppUser? User { get; set; }
        public Book? Book { get; set; }
    }
}
