using LibraryManagement.Features.Data.Models;

namespace LibraryManagement.Features.Repositories.Interfaces
{
    public class LoginResult
    {
        public bool Succeeded { get; set; }
        public bool IsLockedOut { get; set; }
        public bool IsNotAllowed { get; set; }
        public User? User { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
