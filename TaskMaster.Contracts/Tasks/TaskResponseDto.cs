using TaskMaster.Domain.Enums;

namespace TaskMaster.Contracts.Tasks
{
    public class TaskResponseDto
    {
        public int Id { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public Priority Priority { get; set; }

        public TaskItemStatus Status { get; set; }

        public DateTime? DueDate { get; set; }

        public int ProjectId { get; set; }

        public int CreatedByUserId { get; set; }

        // Optional minimal related data (flattened)
        public string CreatedByName { get; set; }
    }
}
