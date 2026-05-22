using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Features.Data.Models
{
    public class AuditLog : BaseModel
    {
        [Key]
        public int Id { get; set; }
        public int? UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public string Details { get; set; } = string.Empty;
        public string IpAddress { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.Now;
        public bool IsSuccess { get; set; } = true;
    }
}
