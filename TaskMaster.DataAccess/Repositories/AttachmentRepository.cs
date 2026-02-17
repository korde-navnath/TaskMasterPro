using Microsoft.EntityFrameworkCore;
using TaskMaster.DataAccess.Context;
using TaskMaster.DataAccess.Interfaces;
using TaskMaster.Domain.Entities;

namespace TaskMaster.DataAccess.Repositories
{
    public class AttachmentRepository(ApplicationDbContext dbContext) : IAttachmentRepository
    {
        private readonly ApplicationDbContext _dbContext = dbContext;

        public async Task<IEnumerable<Attachment>> GetAllAsync()
        {
            return await _dbContext.Attachments
                .Include(a => a.Task)
                .Include(a => a.UploadedByUser)
                .ToListAsync();
        }

        public async Task<IEnumerable<Attachment>> GetByTaskIdAsync(int taskId)
        {
            return await _dbContext.Attachments
                .Where(a => a.TaskId == taskId)
                .Include(a => a.UploadedByUser)
                .ToListAsync();
        }

        public async Task<Attachment?> GetByIdAsync(int id)
        {
            return await _dbContext.Attachments
                .Include(a => a.Task)
                .Include(a => a.UploadedByUser)
                .FirstOrDefaultAsync(a => a.AttachmentId == id);
        }

        public async Task AddAsync(Attachment attachment)
        {
            await _dbContext.Attachments.AddAsync(attachment);
        }

        public void Update(Attachment attachment)
        {
            _dbContext.Attachments.Update(attachment);
        }

        public void Delete(Attachment attachment)
        {
            _dbContext.Attachments.Remove(attachment);
        }

        public async Task SaveChangesAsync()
        {
            await _dbContext.SaveChangesAsync();
        }
    }
}
