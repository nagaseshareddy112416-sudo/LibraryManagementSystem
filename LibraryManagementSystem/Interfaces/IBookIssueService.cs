using LibraryManagementSystem.DTOs;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Interfaces
{
    public interface IBookIssueService
    {
        Task<List<BookIssue>> GetAllAsync();

        Task<string> IssueBookAsync(IssueBookDto dto);

        Task<string> ReturnBookAsync(ReturnBookDto dto);
    }
}