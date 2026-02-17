using TaskMaster.Contracts.Attachment;

namespace TaskMaster.Business.Interfaces
{
    public interface IAttachmentService
    {
        Task<IEnumerable<AttachmentResponseDto>> GetAllAsync();
        Task<IEnumerable<AttachmentResponseDto>> GetByTaskIdAsync(int taskId);
        Task<AttachmentResponseDto> GetByIdAsync(int id);

        Task<AttachmentResponseDto> UploadAsync(CreateAttachmentDto dto, int userId);

        Task<bool> DeleteAsync(int id);
    }

}
