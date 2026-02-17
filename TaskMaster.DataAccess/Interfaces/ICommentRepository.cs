using TaskMaster.Domain.Entities;

namespace TaskMaster.DataAccess.Interfaces
{
    public interface ICommentRepository
    {
        Task<IEnumerable<Comment>> GetAllAsync();
        Task<IEnumerable<Comment>> GetByTaskIdAsync(int taskId);

        Task<Comment?> GetByIdAsync(int id);

        Task AddAsync(Comment comment);

        void UpdateAsync(Comment comment);

        void DeleteAsync(Comment comment);

        Task SaveChangesAsync();
    }
}
