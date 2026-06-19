using LibraryManagementSystem.Data;
using LibraryManagementSystem.DTOs;
using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Services
{
    public class AuthorService : IAuthorService
    {
        private readonly AppDbContext _context;

        public AuthorService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Author>> GetAllAsync()
        {
            return await _context.Authors.ToListAsync();
        }

        public async Task<Author?> GetByIdAsync(int id)
        {
            return await _context.Authors.FindAsync(id);
        }

        public async Task<Author> CreateAsync(CreateAuthorDto dto)
        {
            var author = new Author
            {
                AuthorName = dto.AuthorName
            };

            _context.Authors.Add(author);
            await _context.SaveChangesAsync();

            return author;
        }

        public async Task<bool> UpdateAsync(int id, UpdateAuthorDto dto)
        {
            var author = await _context.Authors.FindAsync(id);

            if (author == null)
                return false;

            author.AuthorName = dto.AuthorName;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var author = await _context.Authors.FindAsync(id);

            if (author == null)
                return false;

            _context.Authors.Remove(author);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}