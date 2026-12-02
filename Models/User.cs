using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SQMS.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(256)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        public string PasswordHash { get; set; } = string.Empty;

        [Required]
        public UserRole Role { get; set; }

        [StringLength(50)]
        public string? RegistrationNo { get; set; }

        public int? DepartmentId { get; set; }

        public bool IsActive { get; set; } = true;

        [ForeignKey(nameof(DepartmentId))]
        public Department? Department { get; set; }

        public ICollection<Query> StudentQueries { get; set; } = new List<Query>();

        public ICollection<Query> AssignedQueries { get; set; } = new List<Query>();

        public ICollection<QueryResponse> QueryResponses { get; set; } = new List<QueryResponse>();
    }
}