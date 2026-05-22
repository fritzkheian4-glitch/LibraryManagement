using LibraryManagement.Features.Data.Models;

namespace LibraryManagement.Features.Services.Interfaces
{
    public interface IDashboardService
    {
        Task<DashboardStats> GetDashboardStatsAsync();
        Task<MemberDashboardStats> GetMemberDashboardStatsAsync(int userId);
    }
}
