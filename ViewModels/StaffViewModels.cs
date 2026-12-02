using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using SQMS.Models;

namespace SQMS.ViewModels
{
    public class StaffDashboardViewModel
    {
        public int OpenQueryCount { get; set; }
    }

    public class StaffQueriesViewModel
    {
        public QueryStatus? Status { get; set; }

        public QueryPriority? Priority { get; set; }

        public List<StaffQueryListItemViewModel> Queries { get; set; } = new();
    }

    public class StaffQueryListItemViewModel
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public QueryStatus Status { get; set; }

        public QueryPriority Priority { get; set; }

        public DateTime CreatedOn { get; set; }

        public string StudentName { get; set; } = string.Empty;
    }

    public class StaffReplyViewModel
    {
        [Required]
        [StringLength(4000)]
        public string Message { get; set; } = string.Empty;

        public bool IsInternalNote { get; set; }
    }

    public class StaffResponseViewModel
    {
        public string Message { get; set; } = string.Empty;

        public bool IsInternalNote { get; set; }

        public DateTime CreatedOn { get; set; }

        public string ResponderName { get; set; } = string.Empty;
    }

    public class StaffQueryDetailsViewModel
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public QueryStatus Status { get; set; }

        public QueryPriority Priority { get; set; }

        public DateTime CreatedOn { get; set; }

        public string StudentName { get; set; } = string.Empty;

        public string StudentEmail { get; set; } = string.Empty;

        public string CategoryName { get; set; } = string.Empty;

        public List<StaffResponseViewModel> Responses { get; set; } = new();

        public StaffReplyViewModel Reply { get; set; } = new();
    }

    public class StaffStatusViewModel
    {
        [Required]
        public QueryStatus Status { get; set; }
    }
}