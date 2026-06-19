using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models
{
    public class BookIssue
    {
        [Key]
        public int IssueId { get; set; }

        public int BookId { get; set; }

        public int StudentId { get; set; }

        public DateTime IssueDate { get; set; }

        public DateTime? ReturnDate { get; set; }

        public string Status { get; set; } = string.Empty;

        public Book? Book { get; set; }

        public Student? Student { get; set; }
    }
}