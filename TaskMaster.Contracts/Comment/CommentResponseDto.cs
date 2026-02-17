namespace TaskMaster.Contracts.Comment
{
    public class CommentResponseDto
    {
        public int CommentId { get; set; }
        public int TaskId { get; set; }
        public int UserId { get; set; }

        public string Content { get; set; } = null!;
        public DateTime CreatedAt { get; set; }

        public string UserName { get; set; } = null!;
    }
}
