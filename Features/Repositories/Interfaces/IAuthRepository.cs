using LibraryManagement.Features.Data.Models;
using LibraryManagement.Features.Data.Enums;

namespace LibraryManagement.Features.Repositories.Interfaces
{
    public interface IAuthRepository
    {
        Task<LoginResult> LoginAsync(string username, string password, string ipAddress = "");
        Task<bool> RegisterAsync(User user);
        Task<bool> UserExistsAsync(string username, string email);
        Task LogAuditAsync(AuditLog log);
    }
}
