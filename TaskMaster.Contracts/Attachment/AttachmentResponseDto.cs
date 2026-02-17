namespace TaskMaster.Contracts.Attachment
{
    public class AttachmentResponseDto
    {
        public int AttachmentId { get; set; }
        public int TaskId { get; set; }

        public string FileName { get; set; } = null!;
        public string FileUrl { get; set; } = null!;

        public DateTime UploadedAt { get; set; }

        public string UploadedByName { get; set; } = null!;
    }
}
