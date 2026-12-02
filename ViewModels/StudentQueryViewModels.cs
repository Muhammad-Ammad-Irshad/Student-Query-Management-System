using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using SQMS.Models;

namespace SQMS.ViewModels
{
    public class StudentQueryListItemViewModel
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public QueryStatus Status { get; set; }

        public DateTime CreatedOn { get; set; }

        public string DepartmentName { get; set; } = "Not assigned";
    }

    public class StudentQueryFormViewModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Select a category.")]
        public int CategoryId { get; set; }

        [Required]
        [StringLength(4000)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public QueryPriority Priority { get; set; } = QueryPriority.Medium;

        public IEnumerable<SelectListItem> Categories { get; set; } =
            Enumerable.Empty<SelectListItem>();
    }

    public class StudentQueryResponseViewModel
    {
        public string Message { get; set; } = string.Empty;

        public DateTime CreatedOn { get; set; }

        public string ResponderName { get; set; } = string.Empty;
    }

    public class StudentQueryDetailsViewModel
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public QueryStatus Status { get; set; }

        public QueryPriority Priority { get; set; }

        public DateTime CreatedOn { get; set; }

        public bool WasReopened { get; set; }

        public string CategoryName { get; set; } = string.Empty;

        public string DepartmentName { get; set; } = "Not assigned";

        public List<StudentQueryResponseViewModel> Responses { get; set; } = new();

        public StudentFollowUpViewModel FollowUp { get; set; } = new();
    }

    public class StudentFollowUpViewModel
    {
        [Required]
        [StringLength(4000)]
        public string Message { get; set; } = string.Empty;
    }
}