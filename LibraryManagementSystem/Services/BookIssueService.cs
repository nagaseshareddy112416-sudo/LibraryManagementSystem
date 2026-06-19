using LibraryManagementSystem.Data;
using LibraryManagementSystem.DTOs;
using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Services
{
    public class BookIssueService : IBookIssueService
    {
        private readonly AppDbContext _context;

        public BookIssueService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<BookIssue>> GetAllAsync()
        {
            return await _context.BookIssues
                .Include(x => x.Book)
                .Include(x => x.Student)
                .ToListAsync();
        }

        public async Task<string> IssueBookAsync(IssueBookDto dto)
        {
            var book = await _context.Books.FindAsync(dto.BookId);

            if (book == null)
                return "Book not found";

            if (book.Quantity <= 0)
                return "Book is out of stock";

            var student = await _context.Students.FindAsync(dto.StudentId);

            if (student == null)
                return "Student not found";

            var issue = new BookIssue
            {
                BookId = dto.BookId,
                StudentId = dto.StudentId,
                IssueDate = DateTime.Now,
                Status = "Issued"
            };

            book.Quantity--;

            _context.BookIssues.Add(issue);

            await _context.SaveChangesAsync();

            return "Book Issued Successfully";
        }

        public async Task<string> ReturnBookAsync(ReturnBookDto dto)
        {
            var issue = await _context.BookIssues
                .FirstOrDefaultAsync(x => x.IssueId == dto.IssueId);

            if (issue == null)
                return "Issue record not found";

            if (issue.Status == "Returned")
                return "Book already returned";

            var book = await _context.Books.FindAsync(issue.BookId);

            if (book != null)
            {
                book.Quantity++;
            }

            issue.ReturnDate = DateTime.Now;
            issue.Status = "Returned";

            await _context.SaveChangesAsync();

            return "Book Returned Successfully";
        }
    }
}