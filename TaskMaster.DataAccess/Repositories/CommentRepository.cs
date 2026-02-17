using Microsoft.EntityFrameworkCore;
using TaskMaster.DataAccess.Context;
using TaskMaster.DataAccess.Interfaces;
using TaskMaster.Domain.Entities;

namespace TaskMaster.DataAccess.Repositories
{
    public class CommentRepository(ApplicationDbContext dbContext) : ICommentRepository
    {
        private readonly ApplicationDbContext _dbContext = dbContext;

        public async Task<IEnumerable<Comment>> GetAllAsync()
        {
            return await _dbContext.Comments
                .Include(c => c.User)
                .Include(c => c.Task)
                .ToListAsync();
        }
        public async Task<IEnumerable<Comment>> GetByTaskIdAsync(int taskId)
        {
            return await _dbContext.Comments
                .Where(c => c.TaskId == taskId)
                .Include(c => c.User)
                .ToListAsync();
        }
        public async Task<Comment?> GetByIdAsync(int id)
        {
            return await _dbContext.Comments
                .Include(c => c.User)
                .Include(c => c.Task)
                .FirstOrDefaultAsync(c => c.CommentId == id);
        }
        public async Task AddAsync(Comment comment)
        { 
             await _dbContext.Comments.AddAsync(comment);
        }
        public void UpdateAsync(Comment comment)
        {
            _dbContext.Comments.Update(comment);
        }
        public void DeleteAsync(Comment comment)
        {
            _dbContext.Comments.Remove(comment);
        }
        public async Task SaveChangesAsync()
        {
            await _dbContext.SaveChangesAsync();
        }
    }
    
}
