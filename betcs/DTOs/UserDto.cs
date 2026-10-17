namespace betcs.DTOs
{
    public class UserDto
    {
        public int UserId { get; set; }

        public string Username { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string FirstName { get; set; } = string.Empty;

        public string? MiddleName { get; set; }

        public string LastName { get; set; } = string.Empty;

        public string? Phone { get; set; }

        public string Role { get; set; } = string.Empty;

        public DateTime DateModified { get; set; }

        public int? ModifiedBy { get; set; }

        public string? ModifiedByFirstName { get; set; }

        public string? ModifiedByLastName { get; set; }

        public bool IsActive { get; set; }
    }
}