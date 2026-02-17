using System.ComponentModel.DataAnnotations;

namespace TaskMaster.Contracts.Project
{
    public class CreateProjectDto
    {
        [Required]
        [MaxLength(200)]
        public string ProjectName { get; set; } = null!;

        [MaxLength(1000)]
        public string? Description { get; set; }

        [Required]
        public int OwnerId { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }
    }
}
