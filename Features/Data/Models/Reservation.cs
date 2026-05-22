using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagement.Features.Data.Models
{
    public class Reservation : BaseModel
    {
        [Key]
        public int Id { get; set; }

        public int BookId { get; set; }
        [ForeignKey(nameof(BookId))]
        public Book Book { get; set; } = default!;

        public int UserId { get; set; }
        [ForeignKey(nameof(UserId))]
        public User User { get; set; } = default!;

        public DateTime ReservationDate { get; set; } = DateTime.Now;
        public ReservationStatus Status { get; set; } = ReservationStatus.Pending;
        public DateTime? NotificationSentDate { get; set; }
        public DateTime? PickupDeadline { get; set; }
    }

    public enum ReservationStatus
    {
        Pending,
        ReadyForPickup,
        Fulfilled,
        Cancelled,
        Expired
    }
}
