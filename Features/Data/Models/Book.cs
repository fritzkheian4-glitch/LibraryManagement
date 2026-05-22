using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagement.Features.Data.Models
{
    public class Book : BaseModel
    {
        [Key]
        public int Id { get; set; }
        [Required, MaxLength(255)]
        public string Title { get; set; } = string.Empty;

        public int AuthorId { get; set; }
        [ForeignKey(nameof(AuthorId))]
        public Author Author { get; set; } = default!;

        [Required, MaxLength(20)]
        public string ISBN { get; set; } = string.Empty;
        public string? Publisher { get; set; }
        public int PublicationYear { get; set; }
        public string? Genre { get; set; }
        public int TotalCopies { get; set; }
        public int AvailableCopies { get; set; }
        [Timestamp]
        public byte[]? RowVersion { get; set; }

        public int CategoryId { get; set; }
        [ForeignKey(nameof(CategoryId))]
        public Category Category { get; set; } = default!;

        public ICollection<BorrowRecord> BorrowRecords { get; set; } = new List<BorrowRecord>();
        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    }
}
