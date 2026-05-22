using LibraryManagement.Features.Data;
using LibraryManagement.Features.Data.Models;
using LibraryManagement.Features.Data.Enums;
using LibraryManagement.Features.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Features.Repositories.Implementations
{
    public class ReservationRepository : IReservationRepository
    {
        private readonly AppDbContext _context;

        public ReservationRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Reservation>> GetAllAsync()
        {
            return await _context.Reservations
                .Include(r => r.Book)
                .Include(r => r.User)
                .OrderByDescending(r => r.ReservationDate)
                .ToListAsync();
        }

        public async Task<Reservation?> GetByIdAsync(int id)
        {
            return await _context.Reservations
                .Include(r => r.Book)
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<bool> ReserveBookAsync(Reservation reservation)
        {
            var book = await _context.Books.FindAsync(reservation.BookId);
            if (book == null) return false;

            // Only allow reservation if book is NOT available
            if (book.AvailableCopies > 0) return false;

            // Check if user already has an active reservation for this book
            var existingReservation = await _context.Reservations
                .AnyAsync(r => r.UserId == reservation.UserId && r.BookId == reservation.BookId && 
                             (r.Status == ReservationStatus.Pending || r.Status == ReservationStatus.ReadyForPickup));
            if (existingReservation) return false;

            // Check if user already has the book borrowed
            var existingBorrow = await _context.BorrowRecords
                .AnyAsync(br => br.UserId == reservation.UserId && br.BookId == reservation.BookId && br.Status != BorrowStatus.Returned);
            if (existingBorrow) return false;

            reservation.ReservationDate = DateTime.Now;
            reservation.Status = ReservationStatus.Pending;

            _context.Reservations.Add(reservation);

            // Log activity
            _context.AuditLogs.Add(new AuditLog
            {
                UserId = reservation.UserId,
                Action = "Reserve",
                Details = $"Book '{book.Title}' reserved.",
                IsSuccess = true
            });

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> CancelReservationAsync(int id)
        {
            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation == null) return false;

            reservation.Status = ReservationStatus.Cancelled;
            reservation.UpdatedAt = DateTime.Now;
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<IEnumerable<Reservation>> GetPendingReservationsAsync()
        {
            return await _context.Reservations
                .Include(r => r.Book)
                .Include(r => r.User)
                .Where(r => r.Status == ReservationStatus.Pending || r.Status == ReservationStatus.ReadyForPickup)
                .ToListAsync();
        }

        public async Task<bool> UpdateStatusAsync(int id, ReservationStatus status)
        {
            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation == null) return false;

            reservation.Status = status;
            reservation.UpdatedAt = DateTime.Now;
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<IEnumerable<Reservation>> GetReservationsByUserIdAsync(int userId)
        {
            return await _context.Reservations
                .Include(r => r.Book)
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.ReservationDate)
                .ToListAsync();
        }

        public async Task<Reservation?> GetNextInQueueAsync(int bookId)
        {
            return await _context.Reservations
                .Where(r => r.BookId == bookId && r.Status == ReservationStatus.Pending)
                .OrderBy(r => r.ReservationDate)
                .FirstOrDefaultAsync();
        }
    }
}
