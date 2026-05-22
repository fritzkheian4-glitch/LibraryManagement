using LibraryManagement.Features.Data;
using LibraryManagement.Features.Data.Enums;
using LibraryManagement.Features.Data.Models;
using LibraryManagement.Features.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Features.Services.Implementations
{
    public class DashboardService : IDashboardService
    {
        private readonly AppDbContext _context;

        public DashboardService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardStats> GetDashboardStatsAsync()
        {
            var stats = new DashboardStats();

            stats.TotalBooks = await _context.Books.CountAsync();
            stats.TotalUsers = await _context.Users.CountAsync();
            stats.TotalAuthors = await _context.Authors.CountAsync();
            stats.TotalCategories = await _context.Categories.CountAsync();
            
            var borrowRecords = await _context.BorrowRecords
                .Include(br => br.Book)
                .Include(br => br.User)
                .ToListAsync();

            stats.ActiveBorrows = borrowRecords.Count(br => br.Status == BorrowStatus.Borrowed);
            stats.OverdueBorrows = borrowRecords.Count(br => br.Status == BorrowStatus.Borrowed && br.DueDate < DateTime.Now);
            
            stats.RecentActivity = borrowRecords
                .OrderByDescending(br => br.BorrowDate)
                .Take(5)
                .ToList();

            return stats;
        }

        public async Task<MemberDashboardStats> GetMemberDashboardStatsAsync(int userId)
        {
            var stats = new MemberDashboardStats();

            var borrows = await _context.BorrowRecords
                .Include(br => br.Book)
                .Where(br => br.UserId == userId)
                .ToListAsync();

            stats.ActiveBorrows = borrows.Count(br => br.Status == BorrowStatus.Borrowed || br.Status == BorrowStatus.Overdue);
            stats.OverdueBorrows = borrows.Count(br => br.Status == BorrowStatus.Overdue || (br.Status == BorrowStatus.Borrowed && br.DueDate < DateTime.Now));
            stats.RecentBorrows = borrows.OrderByDescending(br => br.BorrowDate).Take(3).ToList();

            var reservations = await _context.Reservations
                .Include(r => r.Book)
                .Where(r => r.UserId == userId)
                .ToListAsync();

            stats.ActiveReservations = reservations.Count(r => r.Status == ReservationStatus.Pending || r.Status == ReservationStatus.ReadyForPickup);
            stats.ReadyForPickupCount = reservations.Count(r => r.Status == ReservationStatus.ReadyForPickup);
            stats.RecentReservations = reservations.OrderByDescending(r => r.ReservationDate).Take(3).ToList();

            return stats;
        }
    }
}
