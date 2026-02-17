namespace TaskMaster.Contracts.Project
{
    public class ProjectResponseDto
    {
        public int ProjectId { get; set; }

        public string ProjectName { get; set; } = null!;

        public string? Description { get; set; }

        public int OwnerId { get; set; }

        public string OwnerName { get; set; } = null!;

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public bool IsActive { get; set; }
    }
}
