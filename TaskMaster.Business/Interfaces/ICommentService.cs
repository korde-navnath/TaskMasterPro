using TaskMaster.Contracts.Comment;

namespace TaskMaster.Business.Interfaces
{
    public interface ICommentService
    {
        Task<IEnumerable<CommentResponseDto>> GetAllAsync();
        Task<IEnumerable<CommentResponseDto>> GetByTaskIdAsync(int taskId);
        Task<CommentResponseDto> GetByIdAsync(int id);
        Task<CommentResponseDto> CreateAsync(CreateCommentDto dto, int userId);
        Task<bool> UpdateAsync(int id, UpdateCommentDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
