using LibraryManagement.Features.Data;
using LibraryManagement.Features.Data.Enums;
using LibraryManagement.Features.Data.Models;
using LibraryManagement.Features.Repositories.Implementations;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace LibraryManagement.Tests
{
    public class BorrowReservationTests
    {
        private AppDbContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            return new AppDbContext(options);
        }

        [Fact]
        public async Task BorrowBook_WhenAvailable_DecrementsStock()
        {
            // Arrange
            var context = GetDbContext();
            var borrowRepo = new BorrowRepository(context);
            
            var user = new User { Id = 1, Name = "Test User", Username = "user", Password = "hashed_password", IsActive = true, Email = "u@e.com" };
            var book = new Book { Id = 1, Title = "Test Book", AvailableCopies = 5, TotalCopies = 5, ISBN = "123" };
            context.Users.Add(user);
            context.Books.Add(book);
            await context.SaveChangesAsync();

            var record = new BorrowRecord { UserId = user.Id, BookId = book.Id };

            // Act
            var result = await borrowRepo.BorrowBookAsync(record);

            // Assert
            Assert.True(result);
            var updatedBook = await context.Books.FindAsync(book.Id);
            Assert.Equal(4, updatedBook.AvailableCopies);
        }

        [Fact]
        public async Task BorrowBook_WhenUnavailable_Fails()
        {
            // Arrange
            var context = GetDbContext();
            var borrowRepo = new BorrowRepository(context);
            
            var user = new User { Id = 1, Name = "Test User", Username = "user", Password = "hashed_password", IsActive = true, Email = "u@e.com" };
            var book = new Book { Id = 1, Title = "Test Book", AvailableCopies = 0, TotalCopies = 5, ISBN = "123" };
            context.Users.Add(user);
            context.Books.Add(book);
            await context.SaveChangesAsync();

            var record = new BorrowRecord { UserId = user.Id, BookId = book.Id };

            // Act
            var result = await borrowRepo.BorrowBookAsync(record);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task ReturnBook_WhenReserved_NotifiesNextUser()
        {
            // Arrange
            var context = GetDbContext();
            var borrowRepo = new BorrowRepository(context);
            
            var user1 = new User { Id = 1, Name = "User 1", Username = "user1", Password = "hashed_password", IsActive = true, Email = "u1@e.com" };
            var user2 = new User { Id = 2, Name = "User 2", Username = "user2", Password = "hashed_password", IsActive = true, Email = "u2@e.com" };
            var book = new Book { Id = 1, Title = "Test Book", AvailableCopies = 0, TotalCopies = 1, ISBN = "123" };
            var borrow = new BorrowRecord { Id = 1, UserId = user1.Id, BookId = book.Id, Status = BorrowStatus.Borrowed };
            var reservation = new Reservation { Id = 1, UserId = user2.Id, BookId = book.Id, Status = ReservationStatus.Pending };

            context.Users.AddRange(user1, user2);
            context.Books.Add(book);
            context.BorrowRecords.Add(borrow);
            context.Reservations.Add(reservation);
            await context.SaveChangesAsync();

            // Act
            var result = await borrowRepo.ReturnBookAsync(borrow.Id);

            // Assert
            Assert.True(result);
            var updatedRes = await context.Reservations.FindAsync(reservation.Id);
            Assert.Equal(ReservationStatus.ReadyForPickup, updatedRes.Status);
            Assert.NotNull(updatedRes.PickupDeadline);
            
            var updatedBook = await context.Books.FindAsync(book.Id);
            Assert.Equal(0, updatedBook.AvailableCopies); // Still 0 because it's held for user2
        }

        [Fact]
        public async Task ReserveBook_WhenAvailable_Fails()
        {
            // Arrange
            var context = GetDbContext();
            var resRepo = new ReservationRepository(context);
            
            var user = new User { Id = 1, Name = "Test User", Username = "user", Password = "hashed_password", IsActive = true, Email = "u@e.com" };
            var book = new Book { Id = 1, Title = "Test Book", AvailableCopies = 1, TotalCopies = 5, ISBN = "123" };
            context.Users.Add(user);
            context.Books.Add(book);
            await context.SaveChangesAsync();

            var res = new Reservation { UserId = user.Id, BookId = book.Id };

            // Act
            var result = await resRepo.ReserveBookAsync(res);

            // Assert
            Assert.False(result); // Can't reserve available book
        }
    }
}
