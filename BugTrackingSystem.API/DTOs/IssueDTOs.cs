using System.ComponentModel.DataAnnotations;

namespace BugTrackingSystem.API.DTOs
{
    public class CreateIssueDto
    {
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [StringLength(50)]
        public string? Priority { get; set; } = "Medium";
    }

    public class UpdateIssueDto
    {
        [StringLength(200)]
        public string? Title { get; set; }

        public string? Description { get; set; }

        [StringLength(50)]
        public string? Status { get; set; }

        [StringLength(50)]
        public string? Priority { get; set; }
    }
}
