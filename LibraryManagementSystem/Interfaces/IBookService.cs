using LibraryManagementSystem.DTOs;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Interfaces
{
    public interface IBookService
    {
        Task<List<Book>> GetAllAsync();

        Task<Book?> GetByIdAsync(int id);

        Task<Book> CreateAsync(CreateBookDto dto);

        Task<bool> UpdateAsync(int id, UpdateBookDto dto);

        Task<bool> DeleteAsync(int id);
    }
}
