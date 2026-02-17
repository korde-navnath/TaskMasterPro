using TaskMaster.Business.Interfaces;
using TaskMaster.Contracts.Comment;
using TaskMaster.DataAccess.Interfaces;
using TaskMaster.Domain.Entities;
using TaskMaster.Domain.Exceptions;

namespace TaskMaster.Application.Services
{
    public class CommentService(ICommentRepository commentRepository) : ICommentService
    {
        private readonly ICommentRepository _commentRepository = commentRepository;

       

        public async Task<IEnumerable<CommentResponseDto>> GetAllAsync()
        {
            var comments = await _commentRepository.GetAllAsync();

            return comments.Select(MapToResponseDto);
        }

        public async Task<IEnumerable<CommentResponseDto>> GetByTaskIdAsync(int taskId)
        {
            var comments = await _commentRepository.GetByTaskIdAsync(taskId);

            return comments.Select(MapToResponseDto);
        }

        public async Task<CommentResponseDto> GetByIdAsync(int id)
        {
            var comment = await _commentRepository.GetByIdAsync(id);

            if (comment == null)
                throw new NotFoundException($"Comment with ID {id} not found.");

            return MapToResponseDto(comment);
        }

        public async Task<CommentResponseDto> CreateAsync(CreateCommentDto dto, int userId)
        {
            var comment = new Comment
            {
                TaskId = dto.TaskId,
                UserId = userId,
                Content = dto.Content,
                CreatedAt = DateTime.UtcNow
            };

            await _commentRepository.AddAsync(comment);
            await _commentRepository.SaveChangesAsync();

            return MapToResponseDto(comment);
        }
        public async Task<bool> UpdateAsync(int id, UpdateCommentDto dto)
        {
            var comment = await _commentRepository.GetByIdAsync(id);

            if (comment == null)
                throw new NotFoundException($"Comment with ID {id} not found.");

            comment.Content = dto.Content;

            _commentRepository.UpdateAsync(comment);
            await _commentRepository.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var comment = await _commentRepository.GetByIdAsync(id);

            if (comment == null)
                throw new NotFoundException($"Comment with ID {id} not found.");

            _commentRepository.DeleteAsync(comment);
            await _commentRepository.SaveChangesAsync();

            return true;
        }

        // -------------------------
        // Private Mapper
        // -------------------------

        private static CommentResponseDto MapToResponseDto(Comment comment)
        {
            return new CommentResponseDto
            {
                CommentId = comment.CommentId,
                TaskId = comment.TaskId,
                UserId = comment.UserId,
                Content = comment.Content,
                CreatedAt = comment.CreatedAt,
                UserName = comment.User != null
                    ? $"{comment.User.FirstName} {comment.User.LastName}"
                    : string.Empty
            };
        }

    }
}
