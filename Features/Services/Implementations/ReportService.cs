using LibraryManagement.Features.Data;
using LibraryManagement.Features.Data.Enums;
using LibraryManagement.Features.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Features.Services.Implementations
{
    public class ReportService
    {
        private readonly AppDbContext _context;

        public ReportService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Book>> GetPopularBooksAsync(int count = 10)
        {
            return await _context.Books
                .Include(b => b.Author)
                .OrderByDescending(b => b.BorrowRecords.Count)
                .Take(count)
                .ToListAsync();
        }

        public async Task<IEnumerable<BorrowRecord>> GetOverdueItemsAsync()
        {
            return await _context.BorrowRecords
                .Include(br => br.Book)
                .Include(br => br.User)
                .Where(br => br.Status == BorrowStatus.Borrowed && DateTime.Now > br.DueDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<MemberActivityReport>> GetMemberActivityAsync()
        {
            return await _context.Users
                .Where(u => u.Role == Roles.Member)
                .Select(u => new MemberActivityReport
                {
                    Name = u.Name ?? string.Empty,
                    Email = u.Email,
                    BorrowCount = _context.BorrowRecords.Count(br => br.UserId == u.Id),
                    ActiveBorrows = _context.BorrowRecords.Count(br => br.UserId == u.Id && br.Status == BorrowStatus.Borrowed)
                })
                .OrderByDescending(x => x.BorrowCount)
                .ToListAsync();
        }

        public async Task<InventoryStatus> GetInventoryStatusAsync()
        {
            return new InventoryStatus
            {
                TotalBooks = await _context.Books.SumAsync(b => b.TotalCopies),
                AvailableBooks = await _context.Books.SumAsync(b => b.AvailableCopies),
                BorrowedBooks = await _context.BorrowRecords.CountAsync(br => br.Status == BorrowStatus.Borrowed),
                TotalCategories = await _context.Categories.CountAsync()
            };
        }
    }
}
