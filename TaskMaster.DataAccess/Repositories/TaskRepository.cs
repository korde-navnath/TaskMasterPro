using Microsoft.EntityFrameworkCore;
using TaskMaster.DataAccess.Context;
using TaskMaster.DataAccess.Interfaces;
using TaskMaster.Domain.Entities;

namespace TaskMaster.DataAccess.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public TaskRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<TaskItem?> GetByIdAsync(int id)
        {
            return await _dbContext.Tasks
                .Include(t => t.CreatedByUser)
                .FirstOrDefaultAsync(t => t.TaskId == id);
        }

        public IQueryable<TaskItem> GetQueryable()
        {
            return _dbContext.Tasks
                .Include(t => t.CreatedByUser)
                .AsQueryable();
        }

        public async Task AddAsync(TaskItem task)
        {
            await _dbContext.Tasks.AddAsync(task);
        }

        public void Update(TaskItem task)
        {
            _dbContext.Tasks.Update(task);
        }

        public void Delete(TaskItem task)
        {
            _dbContext.Tasks.Remove(task);
        }

        public async Task SaveChangesAsync()
        {
            await _dbContext.SaveChangesAsync();
        }
    }
}
