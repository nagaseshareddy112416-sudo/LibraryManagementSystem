namespace LibraryManagementSystem.Models
{
    public class Book
    {
        public int BookId { get; set; }

        public string Title { get; set; } = string.Empty;

        public string ISBN { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public int AuthorId { get; set; }

        public int CategoryId { get; set; }

        public Author? Author { get; set; }

        public Category? Category { get; set; }
    }
}