using LibraryManagement.Features.Data.Models;

namespace LibraryManagement.Features.Repositories.Interfaces
{
    public interface IReservationRepository
    {
        Task<IEnumerable<Reservation>> GetAllAsync();
        Task<Reservation?> GetByIdAsync(int id);
        Task<bool> ReserveBookAsync(Reservation reservation);
        Task<bool> CancelReservationAsync(int id);
        Task<IEnumerable<Reservation>> GetPendingReservationsAsync();
        Task<bool> UpdateStatusAsync(int id, ReservationStatus status);
        Task<IEnumerable<Reservation>> GetReservationsByUserIdAsync(int userId);
        Task<Reservation?> GetNextInQueueAsync(int bookId);
    }
}
