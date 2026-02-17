using TaskMaster.Domain.Entities;

namespace TaskMaster.DataAccess.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByIdAsync(int userId);

        Task<User?> GetByEmailAsync(string email);

        Task<List<User>> GetAllAsync();

        Task AddAsync(User user);

        void Update(User user);

        void Delete(User user);

        Task SaveChangesAsync();
    }
}
