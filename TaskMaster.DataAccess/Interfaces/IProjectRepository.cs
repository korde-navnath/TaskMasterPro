using TaskMaster.Domain.Entities;

namespace TaskMaster.DataAccess.Interfaces
{
    public interface IProjectRepository
    {
        Task<IEnumerable<Project>> GetAllAsync();
        Task<Project?> GetByIdAsync(int id);
        Task AddAsync(Project project);
        void Update(Project project);
        void Delete(Project project0);
        Task SaveChangesAsync();
    }
}
