using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SQMS.Models
{
    public class QueryResponse
    {
        public int Id { get; set; }

        [Required]
        public int QueryId { get; set; }

        [Required]
        public int ResponderId { get; set; }

        [Required]
        [StringLength(4000)]
        public string Message { get; set; } = string.Empty;

        public bool IsInternalNote { get; set; }

        [Required]
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

        [ForeignKey(nameof(QueryId))]
        public Query Query { get; set; } = null!;

        [ForeignKey(nameof(ResponderId))]
        public User Responder { get; set; } = null!;
    }
}