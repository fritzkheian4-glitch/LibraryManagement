using System.Text.Json;
using LibraryManagement.Features.Data;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Features.Services.Implementations
{
    public class BackupService
    {
        private readonly AppDbContext _context;
        private readonly string _backupFolder = "Backups";

        public BackupService(AppDbContext context)
        {
            _context = context;
            if (!Directory.Exists(_backupFolder))
            {
                Directory.CreateDirectory(_backupFolder);
            }
        }

        public async Task<string> CreateBackupAsync()
        {
            var backupData = new
            {
                Users = await _context.Users.ToListAsync(),
                Books = await _context.Books.ToListAsync(),
                Categories = await _context.Categories.ToListAsync(),
                BorrowRecords = await _context.BorrowRecords.ToListAsync(),
                Reservations = await _context.Reservations.ToListAsync()
            };

            var json = JsonSerializer.Serialize(backupData, new JsonSerializerOptions { WriteIndented = true });
            var fileName = $"backup_{DateTime.Now:yyyyMMdd_HHmmss}.json";
            var filePath = Path.Combine(_backupFolder, fileName);
            await File.WriteAllTextAsync(filePath, json);
            return filePath;
        }

        public async Task<bool> RestoreBackupAsync(string filePath)
        {
            if (!File.Exists(filePath)) return false;

            var json = await File.ReadAllTextAsync(filePath);
            var backupData = JsonSerializer.Deserialize<BackupContainer>(json);

            if (backupData == null) return false;

            // Clear existing data (Be careful in production!)
            _context.Reservations.RemoveRange(_context.Reservations);
            _context.BorrowRecords.RemoveRange(_context.BorrowRecords);
            _context.Books.RemoveRange(_context.Books);
            _context.Categories.RemoveRange(_context.Categories);
            _context.Users.RemoveRange(_context.Users);
            await _context.SaveChangesAsync();

            // Restore data
            if (backupData.Categories != null) _context.Categories.AddRange(backupData.Categories);
            if (backupData.Users != null) _context.Users.AddRange(backupData.Users);
            await _context.SaveChangesAsync();

            if (backupData.Books != null) _context.Books.AddRange(backupData.Books);
            await _context.SaveChangesAsync();

            if (backupData.BorrowRecords != null) _context.BorrowRecords.AddRange(backupData.BorrowRecords);
            if (backupData.Reservations != null) _context.Reservations.AddRange(backupData.Reservations);
            
            return await _context.SaveChangesAsync() > 0;
        }

        private class BackupContainer
        {
            public List<Data.Models.User>? Users { get; set; }
            public List<Data.Models.Book>? Books { get; set; }
            public List<Data.Models.Category>? Categories { get; set; }
            public List<Data.Models.BorrowRecord>? BorrowRecords { get; set; }
            public List<Data.Models.Reservation>? Reservations { get; set; }
        }
    }
}
