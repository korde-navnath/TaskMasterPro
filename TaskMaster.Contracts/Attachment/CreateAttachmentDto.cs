using System.ComponentModel.DataAnnotations;

namespace TaskMaster.Contracts.Attachment
{
    public class CreateAttachmentDto
    {
        [Required]
        public int TaskId { get; set; }

        [Required]
        public IFormFile File { get; set; } = null!;
    }
}
