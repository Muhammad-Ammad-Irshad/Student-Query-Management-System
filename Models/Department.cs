using System.ComponentModel.DataAnnotations;

namespace SQMS.Models
{
    public class Department
    {
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        public ICollection<User> StaffMembers { get; set; } = new List<User>();

        public ICollection<Query> Queries { get; set; } = new List<Query>();
    }
}