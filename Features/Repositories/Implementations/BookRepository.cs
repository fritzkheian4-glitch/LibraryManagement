using LibraryManagement.Features.Data;
using LibraryManagement.Features.Data.Models;
using LibraryManagement.Features.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Features.Repositories.Implementations
{
    public class BookRepository : IBookRepository
    {
        private readonly AppDbContext _context;

        public BookRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Book>> GetAllAsync()
        {
            return await _context.Books
                .Include(b => b.Category)
                .Include(b => b.Author)
                .ToListAsync();
        }

        public async Task<Book?> GetByIdAsync(int id)
        {
            return await _context.Books
                .Include(b => b.Category)
                .Include(b => b.Author)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<bool> AddAsync(Book book)
        {
            book.AvailableCopies = book.TotalCopies;
            _context.Books.Add(book);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> UpdateAsync(Book book)
        {
            _context.Books.Update(book);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null) return false;
            _context.Books.Remove(book);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<IEnumerable<Book>> SearchAsync(string term)
        {
            if (string.IsNullOrWhiteSpace(term)) return await GetAllAsync();

            return await _context.Books
                .Include(b => b.Category)
                .Include(b => b.Author)
                .Where(b => b.Title.Contains(term) || 
                            b.Author.Name.Contains(term) || 
                            b.ISBN.Contains(term) || 
                            (b.Genre != null && b.Genre.Contains(term)) ||
                            (b.Publisher != null && b.Publisher.Contains(term)))
                .ToListAsync();
        }
    }
}
