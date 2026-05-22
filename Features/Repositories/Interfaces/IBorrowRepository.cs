using LibraryManagement.Features.Data.Models;

namespace LibraryManagement.Features.Repositories.Interfaces
{
    public interface IBorrowRepository
    {
        Task<IEnumerable<BorrowRecord>> GetAllAsync();
        Task<BorrowRecord?> GetByIdAsync(int id);
        Task<bool> BorrowBookAsync(BorrowRecord record);
        Task<bool> ReturnBookAsync(int recordId);
        Task<IEnumerable<BorrowRecord>> GetActiveBorrowsAsync();
        Task<IEnumerable<BorrowRecord>> GetBorrowsByUserIdAsync(int userId);
    }
}
