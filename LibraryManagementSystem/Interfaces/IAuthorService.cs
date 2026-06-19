using LibraryManagementSystem.DTOs;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Interfaces
{
    public interface IAuthorService
    {
        Task<List<Author>> GetAllAsync();

        Task<Author?> GetByIdAsync(int id);

        Task<Author> CreateAsync(CreateAuthorDto dto);

        Task<bool> UpdateAsync(int id, UpdateAuthorDto dto);

        Task<bool> DeleteAsync(int id);
    }
}