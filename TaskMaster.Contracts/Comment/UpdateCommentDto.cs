using System.ComponentModel.DataAnnotations;

namespace TaskMaster.Contracts.Comment
{
    public class UpdateCommentDto
    {
        [Required]
        [MaxLength(1000)]
        public string Content { get; set; } = null!;
    }
}
