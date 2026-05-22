using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Features.Data.Models
{
    public class Author : BaseModel
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        public string? Biography { get; set; }

        public virtual ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
