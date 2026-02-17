using TaskMaster.Domain.Entities;

namespace TaskMaster.DataAccess.Interfaces
{
    public interface ITaskRepository
    {
        Task<TaskItem?> GetByIdAsync(int id);

        IQueryable<TaskItem> GetQueryable();

        Task AddAsync(TaskItem task);

        void Update(TaskItem task);

        void Delete(TaskItem task);

        Task SaveChangesAsync();
    }
}
