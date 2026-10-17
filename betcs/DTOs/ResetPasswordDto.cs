using System.ComponentModel.DataAnnotations;

namespace betcs.DTOs
{
    public class ResetPasswordDto
    {
        [Required]
        [MinLength(8)]
        public string NewPassword { get; set; } = string.Empty;
    }
}