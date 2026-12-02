using System.ComponentModel.DataAnnotations;

namespace SQMS.Models
{
    public enum QueryStatus
    {
        Submitted,

        Assigned,

        [Display(Name = "In Progress")]
        InProgress,

        Resolved,

        Closed
    }

    public enum QueryPriority
    {
        Low,
        Medium,
        High
    }

    public enum UserRole
    {
        Student,
        Staff,
        Admin
    }
}