using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using SQMS.Models;

namespace SQMS.ViewModels
{
    public class AdminDashboardViewModel
    {
        public List<StatusCountViewModel> StatusCounts { get; set; } = new();

        public List<DepartmentCountViewModel> DepartmentCounts { get; set; } = new();
    }

    public class StatusCountViewModel
    {
        public QueryStatus Status { get; set; }

        public int Count { get; set; }
    }

    public class DepartmentCountViewModel
    {
        public string DepartmentName { get; set; } = string.Empty;

        public int Count { get; set; }
    }

    public class AdminUserListItemViewModel
    {
        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public UserRole Role { get; set; }

        public string? DepartmentName { get; set; }

        public bool IsActive { get; set; }
    }

    public class AdminUserFormViewModel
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
        public UserRole Role { get; set; }

        [StringLength(50)]
        public string? RegistrationNo { get; set; }

        public int? DepartmentId { get; set; }

        [DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 8)]
        public string? Password { get; set; }

        public bool IsActive { get; set; } = true;

        public IEnumerable<SelectListItem> Departments { get; set; } =
            Enumerable.Empty<SelectListItem>();
    }

    public class AdminDepartmentFormViewModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }
    }

    public class AdminCategoryFormViewModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
    }

    public class AdminQueryListItemViewModel
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string StudentName { get; set; } = string.Empty;

        public string? DepartmentName { get; set; }

        public string? AssignedStaffName { get; set; }

        public QueryStatus Status { get; set; }

        public QueryPriority Priority { get; set; }

        public DateTime CreatedOn { get; set; }
    }

    public class AdminQueryAssignmentViewModel
    {
        public int Id { get; set; }

        [Required]
        public int DepartmentId { get; set; }

        public int? AssignedStaffId { get; set; }

        public IEnumerable<SelectListItem> Departments { get; set; } =
            Enumerable.Empty<SelectListItem>();

        public IEnumerable<SelectListItem> StaffMembers { get; set; } =
            Enumerable.Empty<SelectListItem>();
    }

    public class AdminQueryDetailsViewModel
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public QueryStatus Status { get; set; }

        public QueryPriority Priority { get; set; }

        public DateTime CreatedOn { get; set; }

        public string StudentName { get; set; } = string.Empty;

        public string CategoryName { get; set; } = string.Empty;

        public string? DepartmentName { get; set; }

        public string? AssignedStaffName { get; set; }

        public List<AdminResponseViewModel> Responses { get; set; } = new();
    }

    public class AdminResponseViewModel
    {
        public string Message { get; set; } = string.Empty;

        public string ResponderName { get; set; } = string.Empty;

        public bool IsInternalNote { get; set; }

        public DateTime CreatedOn { get; set; }
    }
}