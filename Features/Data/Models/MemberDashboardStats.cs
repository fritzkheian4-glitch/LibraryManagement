namespace LibraryManagement.Features.Data.Models
{
    public class MemberDashboardStats
    {
        public int ActiveBorrows { get; set; }
        public int OverdueBorrows { get; set; }
        public int ActiveReservations { get; set; }
        public int ReadyForPickupCount { get; set; }
        public List<BorrowRecord> RecentBorrows { get; set; } = new();
        public List<Reservation> RecentReservations { get; set; } = new();
    }
}
