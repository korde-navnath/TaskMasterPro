using System.ComponentModel.DataAnnotations;

namespace TaskMaster.Contracts.Project
{
    public class UpdateProjectDto
    {
        [Required]
        [MaxLength(200)]
        public string ProjectName { get; set; } = null!;

        [MaxLength(1000)]
        public string? Description { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public bool IsActive { get; set; }
    }
}
