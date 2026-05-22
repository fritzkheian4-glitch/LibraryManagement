using LibraryManagement.Features.Data;
using LibraryManagement.Features.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Features.Services.Implementations
{
    public class ReservationCleanupService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<ReservationCleanupService> _logger;

        public ReservationCleanupService(IServiceProvider serviceProvider, ILogger<ReservationCleanupService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                _logger.LogInformation("Reservation Cleanup Service is running.");

                try
                {
                    using (var scope = _serviceProvider.CreateScope())
                    {
                        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                        await ProcessExpiredReservations(context);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error occurred while processing expired reservations.");
                }

                // Run every hour
                await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
            }
        }

        private async Task ProcessExpiredReservations(AppDbContext context)
        {
            var now = DateTime.Now;
            var expiredReservations = await context.Reservations
                .Include(r => r.Book)
                .Where(r => r.Status == ReservationStatus.ReadyForPickup && r.PickupDeadline < now)
                .ToListAsync();

            foreach (var reservation in expiredReservations)
            {
                _logger.LogInformation($"Reservation {reservation.Id} for book {reservation.BookId} has expired.");
                
                reservation.Status = ReservationStatus.Expired;
                reservation.UpdatedAt = now;

                // Check if someone else is waiting
                var nextInQueue = await context.Reservations
                    .Where(r => r.BookId == reservation.BookId && r.Status == ReservationStatus.Pending)
                    .OrderBy(r => r.ReservationDate)
                    .FirstOrDefaultAsync();

                if (nextInQueue != null)
                {
                    nextInQueue.Status = ReservationStatus.ReadyForPickup;
                    nextInQueue.PickupDeadline = now.AddHours(48);
                    nextInQueue.UpdatedAt = now;
                    _logger.LogInformation($"Notifying next user {nextInQueue.UserId} in queue for book {reservation.BookId}.");
                }
                else
                {
                    // No one else waiting, make book available again
                    if (reservation.Book != null)
                    {
                        reservation.Book.AvailableCopies++;
                        _logger.LogInformation($"Book {reservation.BookId} is now available for general borrowing.");
                    }
                }

                // Log to AuditLog
                context.AuditLogs.Add(new AuditLog
                {
                    UserId = reservation.UserId,
                    Action = "ReservationExpired",
                    Details = $"Reservation for book '{reservation.Book?.Title}' expired.",
                    IsSuccess = true
                });
            }

            if (expiredReservations.Any())
            {
                await context.SaveChangesAsync();
            }
        }
    }
}
