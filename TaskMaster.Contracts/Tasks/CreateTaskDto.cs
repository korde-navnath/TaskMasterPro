using TaskMaster.Domain.Enums;

namespace TaskMaster.Contracts.Tasks
{
    public class CreateTaskDto
    {
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public Priority Priority { get; set; }
        public DateTime? DueDate { get; set; }
        public int ProjectId { get; set; }

        public int AssignedToUserId { get; set; }   // include this
    }

}
