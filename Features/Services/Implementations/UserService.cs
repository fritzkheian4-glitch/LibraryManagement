using LibraryManagement.Features.Data.Models;
using LibraryManagement.Features.Repositories.Interfaces;
using LibraryManagement.Features.Services.Interfaces;
using System.Security.Cryptography;
using System.Text;

namespace LibraryManagement.Features.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;
        public UserService(IUserRepository repo)
        {
            _repo = repo;
        }
        public Task DeleteUser(int id) => _repo.DeleteAsync(id);

        public Task<List<User>> GetAllUsers() => _repo.GetAllAsync();

        public Task<User?> GetUserById(int id) => _repo.GetByIdAsync(id) ?? throw new Exception("User not fould");

        public async Task<User?> Login(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password)) return null;

            var user = await _repo.GetByUsernameAsync(username);

            if (user == null) { return null; }

            // return null when provided password (after hashing) does not match stored password
            if (user.Password != Hash(password))
            { return null; }

            return user;
        }

        public async Task Register(User user)
        {
            if (user == null || string.IsNullOrEmpty(user.Username) || string.IsNullOrEmpty(user.Password))
            {
                throw new ArgumentException("Invalid user details");
            }

            var existingUser = await _repo.GetByUsernameAsync(user.Username);
            if(existingUser != null)
            {
                throw new Exception("Username already exists");
            }

            user.Password = Hash(user.Password);

            await _repo.AddAsync(user);
        }

        public Task UpdateUser(User user) => _repo.UpdateAsync(user);
        private string Hash(string input)
        {
            using var sha = SHA256.Create();
            return Convert.ToHexString(
                sha.ComputeHash(Encoding.UTF8.GetBytes(input))
                );
        }
    }
}
