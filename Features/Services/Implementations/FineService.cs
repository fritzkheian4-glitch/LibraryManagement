using LibraryManagement.Features.Data;
using LibraryManagement.Features.Data.Enums;
using LibraryManagement.Features.Data.Models;
using LibraryManagement.Features.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Features.Services.Implementations
{
    public class FineService : IFineService
    {
        private readonly AppDbContext _context;
        private const decimal DailyFineRate = 1.0m;

        public FineService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<decimal> CalculateFineAsync(int borrowRecordId)
        {
            var record = await _context.BorrowRecords.FindAsync(borrowRecordId);
            if (record == null) return 0;

            if (record.ReturnDate == null && DateTime.Now > record.DueDate)
            {
                var overdueDays = (DateTime.Now - record.DueDate).Days;
                return overdueDays * DailyFineRate;
            }
            
            return record.FineAmount;
        }

        public async Task<bool> PayFineAsync(int borrowRecordId)
        {
            var record = await _context.BorrowRecords.FindAsync(borrowRecordId);
            if (record == null) return false;

            record.IsFinePaid = true;
            record.UpdatedAt = DateTime.Now;
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<IEnumerable<BorrowRecord>> GetOverdueRecordsAsync()
        {
            return await _context.BorrowRecords
                .Include(br => br.Book)
                .Include(br => br.User)
                .Where(br => (br.Status == BorrowStatus.Borrowed && DateTime.Now > br.DueDate) 
                             || br.Status == BorrowStatus.Overdue)
                .ToListAsync();
        }

        public async Task<decimal> GetTotalFinesCollectedAsync()
        {
            return await _context.BorrowRecords
                .Where(br => br.IsFinePaid)
                .SumAsync(br => br.FineAmount);
        }

        public async Task<IEnumerable<BorrowRecord>> GetUnpaidFinesAsync()
        {
            return await _context.BorrowRecords
                .Include(br => br.Book)
                .Include(br => br.User)
                .Where(br => br.FineAmount > 0 && !br.IsFinePaid)
                .ToListAsync();
        }
    }
}
