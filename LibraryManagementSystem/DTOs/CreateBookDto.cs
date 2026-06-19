namespace LibraryManagementSystem.DTOs
{
    public class CreateBookDto
    {
        public string Title { get; set; } = string.Empty;

        public string ISBN { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public int AuthorId { get; set; }

        public int CategoryId { get; set; }
    }
}