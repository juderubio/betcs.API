using System.ComponentModel.DataAnnotations.Schema;

namespace betcs.Models
{
    [Table("tbl_users")]
    public class User
    {
        public int UserId { get; set; }

        public string Username { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public string FirstName { get; set; } = string.Empty;

        public string? MiddleName { get; set; }

        public string LastName { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public int RoleId { get; set; }

        public Role Role { get; set; } = null!;

        public DateTime DateModified { get; set; } = DateTime.UtcNow;

        public int? ModifiedBy { get; set; }

        public bool IsActive { get; set; } = true;

    }
}