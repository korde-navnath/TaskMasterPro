using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaskMaster.Domain.Entities
{
    [Table("Attachments")]
    public class Attachment
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int AttachmentId { get; set; }

        [Required]
        public int TaskId { get; set; }

        [Required]
        [MaxLength(255)]
        public string FileName { get; set; } = null!;

        [Required]
        [MaxLength(500)]
        public string FileUrl { get; set; } = null!;

        [Required]
        public int UploadedBy { get; set; }

        [Required]
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

        // -------- Navigation Properties --------

        [ForeignKey(nameof(TaskId))]
        public TaskItem Task { get; set; } = null!;

        [ForeignKey(nameof(UploadedBy))]
        public User UploadedByUser { get; set; } = null!;
    }
}
