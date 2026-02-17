using TaskMaster.Domain.Entities;

namespace TaskMaster.DataAccess.Interfaces
{
    public interface IAttachmentRepository
    {
        Task<IEnumerable<Attachment>> GetAllAsync();
        Task<IEnumerable<Attachment>> GetByTaskIdAsync(int taskId);
        Task<Attachment?> GetByIdAsync(int id);

        Task AddAsync(Attachment attachment);
        void Update(Attachment attachment);
        void Delete(Attachment attachment);

        Task SaveChangesAsync();
    }
}
