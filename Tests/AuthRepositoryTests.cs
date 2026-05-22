using LibraryManagement.Features.Data;
using LibraryManagement.Features.Data.Enums;
using LibraryManagement.Features.Data.Models;
using LibraryManagement.Features.Repositories.Implementations;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace LibraryManagement.Tests
{
    public class AuthRepositoryTests
    {
        private AppDbContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            return new AppDbContext(options);
        }

        [Fact]
        public async Task RegisterAsync_ForcesMemberRole_EvenIfAnotherRoleIsProvided()
        {
            // Arrange
            var context = GetDbContext();
            var repo = new AuthRepository(context);
            var user = new User
            {
                Name = "Test User",
                Username = "testuser",
                Email = "test@example.com",
                Password = "password123",
                Role = Roles.Admin // Attempt to register as Admin
            };

            // Act
            var result = await repo.RegisterAsync(user);

            // Assert
            Assert.True(result);
            var savedUser = await context.Users.FirstOrDefaultAsync(u => u.Username == "testuser");
            Assert.NotNull(savedUser);
            Assert.Equal(Roles.Member, savedUser.Role); // Should be forced to Member
        }

        [Fact]
        public async Task RegisterAsync_WithWeakPassword_ReturnsFalse()
        {
            // Arrange
            var context = GetDbContext();
            var repo = new AuthRepository(context);
            var user = new User
            {
                Name = "Test User",
                Username = "testuser",
                Email = "test@example.com",
                Password = "short", // too short
                Role = Roles.Member
            };

            // Act
            var result = await repo.RegisterAsync(user);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task LoginAsync_WithMultipleFailedAttempts_DoesNotLockOutUser()
        {
            // Arrange
            var context = GetDbContext();
            var repo = new AuthRepository(context);
            var password = "StrongPassword123";
            var user = new User
            {
                Name = "Test User",
                Username = "no-lockout-user",
                Email = "nolockout@example.com",
                Password = BCrypt.Net.BCrypt.HashPassword(password),
                Role = Roles.Member,
                IsActive = true
            };
            context.Users.Add(user);
            await context.SaveChangesAsync();

            // Act
            for (int i = 0; i < 6; i++)
            {
                await repo.LoginAsync("no-lockout-user", "WrongPassword");
            }

            var result = await repo.LoginAsync("no-lockout-user", "WrongPassword");

            // Assert
            Assert.False(result.IsLockedOut);
            var updatedUser = await context.Users.FirstAsync(u => u.Username == "no-lockout-user");
            Assert.Null(updatedUser.LockoutEnd);
            Assert.Equal(7, updatedUser.AccessFailedCount);
        }

        [Fact]
        public async Task LoginAsync_Successful_ResetsFailedCount()
        {
            // Arrange
            var context = GetDbContext();
            var repo = new AuthRepository(context);
            var password = "StrongPassword123";
            var user = new User
            {
                Name = "Test User",
                Username = "resetuser",
                Email = "reset@example.com",
                Password = BCrypt.Net.BCrypt.HashPassword(password),
                Role = Roles.Member,
                IsActive = true,
                AccessFailedCount = 3
            };
            context.Users.Add(user);
            await context.SaveChangesAsync();

            // Act
            var result = await repo.LoginAsync("resetuser", password);

            // Assert
            Assert.True(result.Succeeded);
            var updatedUser = await context.Users.FirstAsync(u => u.Username == "resetuser");
            Assert.Equal(0, updatedUser.AccessFailedCount);
            Assert.Null(updatedUser.LockoutEnd);
        }

        [Fact]
        public async Task RegisterAsync_SavesFullBCryptHash_WithLongPassword()
        {
            // Arrange
            var context = GetDbContext();
            var repo = new AuthRepository(context);
            var longPassword = "AVeryLongAndSecurePassword123!@#";
            var user = new User
            {
                Name = "Test User",
                Username = "longpass-user",
                Email = "longpass@example.com",
                Password = longPassword,
                Role = Roles.Member
            };

            // Act
            await repo.RegisterAsync(user);
            var savedUser = await context.Users.FirstAsync(u => u.Username == "longpass-user");

            // Assert
            Assert.NotNull(savedUser.Password);
            Assert.Equal(60, savedUser.Password.Length); // BCrypt hash should be exactly 60 chars
        }

        [Fact]
        public async Task LoginAsync_HandlesCaseInsensitiveUsername()
        {
            // Arrange
            var context = GetDbContext();
            var repo = new AuthRepository(context);
            var password = "StrongPassword123";
            var user = new User
            {
                Name = "Test User",
                Username = "MyUsername", // Mixed case
                Email = "case@example.com",
                Password = BCrypt.Net.BCrypt.HashPassword(password),
                Role = Roles.Member,
                IsActive = true
            };
            context.Users.Add(user);
            await context.SaveChangesAsync();

            // Act
            var result = await repo.LoginAsync("myusername", password); // All lowercase

            // Assert
            // Note: This test's success depends on the database provider's collation behavior.
            // For InMemoryDatabase, it's usually case-sensitive by default unless specified.
            // But let's see if we can make it pass or find if it fails.
            Assert.True(result.Succeeded);
        }
    }
}
