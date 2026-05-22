using LibraryManagement.Features.Data;
using LibraryManagement.Features.Data.Models;
using LibraryManagement.Features.Data.Enums;
using LibraryManagement.Features.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Features.Repositories.Implementations
{
    public class AuthRepository : IAuthRepository
    {
        private readonly AppDbContext _context;

        public AuthRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<LoginResult> LoginAsync(string username, string password, string ipAddress = "")
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username.ToLower() == username.ToLower());

            if (user == null)
            {
                await LogAuditAsync(new AuditLog
                {
                    Username = username,
                    Action = "Login",
                    Details = "User not found",
                    IpAddress = ipAddress,
                    IsSuccess = false
                });
                return new LoginResult { Message = "Invalid username or password." };
            }

            if (!BCrypt.Net.BCrypt.Verify(password, user.Password))
            {
                user.AccessFailedCount++;
                await _context.SaveChangesAsync();

                await LogAuditAsync(new AuditLog
                {
                    UserId = user.Id,
                    Username = username,
                    Action = "Login",
                    Details = $"Invalid password attempt ({user.AccessFailedCount})",
                    IpAddress = ipAddress,
                    IsSuccess = false
                });
                return new LoginResult { Message = "Invalid username or password." };
            }

            if (!user.IsActive)
            {
                await LogAuditAsync(new AuditLog
                {
                    UserId = user.Id,
                    Username = username,
                    Action = "Login",
                    Details = "Inactive account",
                    IpAddress = ipAddress,
                    IsSuccess = false
                });
                return new LoginResult { IsNotAllowed = true, Message = "Account is inactive." };
            }

            // Reset failed count on success
            user.AccessFailedCount = 0;
            user.LockoutEnd = null;
            await _context.SaveChangesAsync();

            await LogAuditAsync(new AuditLog
            {
                UserId = user.Id,
                Username = username,
                Action = "Login",
                Details = "Login successful",
                IpAddress = ipAddress,
                IsSuccess = true
            });

            return new LoginResult { Succeeded = true, User = user };
        }

        public async Task LogAuditAsync(AuditLog log)
        {
            _context.AuditLogs.Add(log);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> RegisterAsync(User user)
        {
            if (string.IsNullOrWhiteSpace(user.Password) || user.Password.Length < 8)
            {
                await LogAuditAsync(new AuditLog
                {
                    Username = user.Username,
                    Action = "Register",
                    Details = "Password does not meet requirements",
                    IsSuccess = false
                });
                return false;
            }

            if (user.Password != null)
            {
                user.Password = BCrypt.Net.BCrypt.HashPassword(user.Password);
            }
            
            user.Role = Roles.Member; // Force default role
            user.IsActive = true;
            user.CreatedAt = DateTime.Now;
            
            _context.Users.Add(user);
            var result = await _context.SaveChangesAsync() > 0;

            if (result)
            {
                await LogAuditAsync(new AuditLog
                {
                    UserId = user.Id,
                    Username = user.Username,
                    Action = "Register",
                    Details = $"User registered successfully with role: {user.Role}",
                    IsSuccess = true
                });
            }

            return result;
        }

        public async Task<bool> UserExistsAsync(string username, string email)
        {
            return await _context.Users.AnyAsync(u => u.Username.ToLower() == username.ToLower() || u.Email.ToLower() == email.ToLower());
        }
    }
}
