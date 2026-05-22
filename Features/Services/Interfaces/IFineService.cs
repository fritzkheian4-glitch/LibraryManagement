using LibraryManagement.Features.Data.Models;

namespace LibraryManagement.Features.Services.Interfaces
{
    public interface IFineService
    {
        Task<decimal> CalculateFineAsync(int borrowRecordId);
        Task<bool> PayFineAsync(int borrowRecordId);
        Task<IEnumerable<BorrowRecord>> GetOverdueRecordsAsync();
        Task<decimal> GetTotalFinesCollectedAsync();
        Task<IEnumerable<BorrowRecord>> GetUnpaidFinesAsync();
    }
}
