using System.ComponentModel.DataAnnotations.Schema;

namespace betcs.Models
{
    [Table("tbl_roles")]
    public class Role
    {
        public int RoleId { get; set; }

        public string RoleName { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
    }
}