using LibraryManagement.Features.Data;
using LibraryManagement.Features.Data.Enums;
using LibraryManagement.Features.Data.Models;
using LibraryManagement.Features.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Features.Repositories.Implementations
{
    public class BorrowRepository : IBorrowRepository
    {
        private readonly AppDbContext _context;

        public BorrowRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<BorrowRecord>> GetAllAsync()
        {
            return await _context.BorrowRecords
                .Include(br => br.Book)
                .Include(br => br.User)
                .OrderByDescending(br => br.BorrowDate)
                .ToListAsync();
        }

        public async Task<BorrowRecord?> GetByIdAsync(int id)
        {
            return await _context.BorrowRecords
                .Include(br => br.Book)
                .Include(br => br.User)
                .FirstOrDefaultAsync(br => br.Id == id);
        }

        public async Task<bool> BorrowBookAsync(BorrowRecord record)
        {
            var user = await _context.Users.FindAsync(record.UserId);
            if (user == null || !user.IsActive) return false;

            // Check if user already has this book borrowed and not returned
            var existingBorrow = await _context.BorrowRecords
                .AnyAsync(br => br.UserId == record.UserId && br.BookId == record.BookId && br.Status != BorrowStatus.Returned);
            if (existingBorrow) return false;

            var book = await _context.Books.FindAsync(record.BookId);
            if (book == null) return false;

            // Check for reservation by this user
            var userReservation = await _context.Reservations
                .FirstOrDefaultAsync(r => r.BookId == record.BookId && r.UserId == record.UserId && r.Status == ReservationStatus.ReadyForPickup);

            if (userReservation != null)
            {
                // If they have a reservation ready, they can borrow it. 
                // AvailableCopies was not incremented when the book was returned, so we don't decrement it now.
                userReservation.Status = ReservationStatus.Fulfilled;
                userReservation.UpdatedAt = DateTime.Now;
            }
            else
            {
                // Normal borrowing
                if (book.AvailableCopies <= 0) return false;
                book.AvailableCopies--;
            }

            record.BorrowDate = DateTime.Now;
            record.DueDate = record.BorrowDate.AddDays(14); // Default 14 days
            record.Status = BorrowStatus.Borrowed;
            
            _context.BorrowRecords.Add(record);

            // Log activity
            _context.AuditLogs.Add(new AuditLog
            {
                UserId = record.UserId,
                Action = "Borrow",
                Details = $"Book '{book.Title}' borrowed. Due date: {record.DueDate}",
                IsSuccess = true
            });

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> ReturnBookAsync(int recordId)
        {
            var record = await _context.BorrowRecords
                .Include(br => br.Book)
                .FirstOrDefaultAsync(br => br.Id == recordId);
                
            if (record == null || record.Status == BorrowStatus.Returned) return false;

            var book = record.Book;
            if (book != null)
            {
                // Check for pending reservations
                var nextReservation = await _context.Reservations
                    .Where(r => r.BookId == book.Id && r.Status == ReservationStatus.Pending)
                    .OrderBy(r => r.ReservationDate)
                    .FirstOrDefaultAsync();

                if (nextReservation != null)
                {
                    // If there's a reservation, mark it as ReadyForPickup and give 48 hours
                    nextReservation.Status = ReservationStatus.ReadyForPickup;
                    nextReservation.PickupDeadline = DateTime.Now.AddHours(48);
                    nextReservation.UpdatedAt = DateTime.Now;
                    
                    // Book availability remains unchanged because it's reserved for someone
                }
                else
                {
                    // Only increase available copies if no one is waiting
                    book.AvailableCopies++;
                }
            }

            record.ReturnDate = DateTime.Now;
            record.Status = BorrowStatus.Returned;

            // Calculate fines: $1 per day overdue
            if (record.ReturnDate > record.DueDate)
            {
                var overdueDays = (record.ReturnDate.Value - record.DueDate).Days;
                if (overdueDays > 0)
                {
                    record.FineAmount = overdueDays * 1.0m;
                }
            }

            // Log activity
            _context.AuditLogs.Add(new AuditLog
            {
                UserId = record.UserId,
                Action = "Return",
                Details = $"Book '{book?.Title}' returned. Status: {record.Status}",
                IsSuccess = true
            });

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<IEnumerable<BorrowRecord>> GetActiveBorrowsAsync()
        {
            return await _context.BorrowRecords
                .Include(br => br.Book)
                .Include(br => br.User)
                .Where(br => br.Status == BorrowStatus.Borrowed || br.Status == BorrowStatus.Overdue)
                .ToListAsync();
        }

        public async Task<IEnumerable<BorrowRecord>> GetBorrowsByUserIdAsync(int userId)
        {
            return await _context.BorrowRecords
                .Include(br => br.Book)
                .Where(br => br.UserId == userId)
                .OrderByDescending(br => br.BorrowDate)
                .ToListAsync();
        }
    }
}
