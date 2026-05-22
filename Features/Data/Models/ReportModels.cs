namespace LibraryManagement.Features.Data.Models
{
    public class InventoryStatus
    {
        public int TotalBooks { get; set; }
        public int AvailableBooks { get; set; }
        public int BorrowedBooks { get; set; }
        public int TotalCategories { get; set; }
    }

    public class MemberActivityReport
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int BorrowCount { get; set; }
        public int ActiveBorrows { get; set; }
    }
}
