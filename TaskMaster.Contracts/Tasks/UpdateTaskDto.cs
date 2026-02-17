using TaskMaster.Domain.Enums;

namespace TaskMaster.Contracts.Tasks
{
    public class UpdateTaskDto
    {
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public Priority Priority { get; set; }
        public TaskItemStatus Status { get; set; }
        public DateTime? DueDate { get; set; }
        public int AssignedToUserId { get; set; }
    }



}
