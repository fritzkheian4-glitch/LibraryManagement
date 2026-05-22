using LibraryManagement.Features.Data.Models;

namespace LibraryManagement.Features.Data.Models
{
    public class DashboardStats
    {
        public int TotalBooks { get; set; }
        public int TotalUsers { get; set; }
        public int TotalAuthors { get; set; }
        public int TotalCategories { get; set; }
        public int ActiveBorrows { get; set; }
        public int OverdueBorrows { get; set; }
        public List<BorrowRecord> RecentActivity { get; set; } = new();
    }
}
