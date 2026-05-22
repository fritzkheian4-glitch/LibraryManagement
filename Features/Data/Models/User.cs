using Microsoft.AspNetCore.Mvc.RazorPages;
using LibraryManagement.Features.Data.Enums;
using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Features.Data.Models
{
    public class User : BaseModel
    {
        [Key]
        public int Id { get; set; }
        [Required, MaxLength(100)]
        public string? Name { get; set; }
        [Required, MaxLength(100), EmailAddress]
        public string Email { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        [Required, MaxLength(255)]
        public string? Password { get; set; }
        public Roles Role { get; set; } = Roles.Member;
        public string? Address { get; set; }
        public string? PhoneNumber { get; set; }
        public DateTime MembershipStartDate { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;
        public int AccessFailedCount { get; set; } = 0;
        public DateTime? LockoutEnd { get; set; }
        public bool LockoutEnabled { get; set; } = true;
        [Timestamp]
        public byte[]? RowVersion { get; set; }
    }
}
