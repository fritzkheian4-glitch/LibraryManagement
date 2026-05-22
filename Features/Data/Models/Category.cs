using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Features.Data.Models
{
    public class Category : BaseModel
    {
        [Key]
        public int Id { get; set; }
        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
