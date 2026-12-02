using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel;

namespace SQMS.Models
{
    public class Query
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(4000)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public QueryStatus Status { get; set; } = QueryStatus.Submitted;

        [Required]
        public QueryPriority Priority { get; set; } = QueryPriority.Medium;

        [Required]
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

        [Required]
        public int StudentId { get; set; }

        [Required]
        public int CategoryId { get; set; }

        public int? DepartmentId { get; set; }

        public int? AssignedStaffId { get; set; }

        public bool WasReopened { get; set; }

        [ForeignKey(nameof(StudentId))]
        public User Student { get; set; } = null!;

        [ForeignKey(nameof(CategoryId))]
        public QueryCategory Category { get; set; } = null!;

        [ForeignKey(nameof(DepartmentId))]
        public Department? Department { get; set; }

        [ForeignKey(nameof(AssignedStaffId))]
        public User? AssignedStaff { get; set; }

        public ICollection<QueryResponse> Responses { get; set; } = new List<QueryResponse>();
    }
}