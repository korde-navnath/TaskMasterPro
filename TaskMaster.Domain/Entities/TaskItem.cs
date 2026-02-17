using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TaskMaster.Domain.Enums;

namespace TaskMaster.Domain.Entities
{
    [Table("Tasks")]
    public class TaskItem : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int TaskId { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = null!;

        [MaxLength(1000)]
        public string? Description { get; set; }

        [Required]
        public int ProjectId { get; set; }

        [Required]
        public int AssignedToUserId { get; set; }

        [Required]
        public int CreatedByUserId { get; set; }

        public bool IsDeleted { get; set; }

        [Required]
        public TaskItemStatus Status { get; set; } = TaskItemStatus.TODO;

        [Required]
        public Priority Priority { get; set; } = Priority.MEDIUM;

        public DateTime? DueDate { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        // Navigation Properties

        [ForeignKey(nameof(ProjectId))]
        public Project Project { get; set; } = null!;

        [ForeignKey(nameof(AssignedToUserId))]
        public User AssignedToUser { get; set; } = null!;

        [ForeignKey(nameof(CreatedByUserId))]
        public User CreatedByUser { get; set; } = null!;

        // Collections

        public ICollection<Comment> Comments { get; set; } = new List<Comment>();

        public ICollection<Attachment> Attachments { get; set; } = new List<Attachment>();
    }
}
