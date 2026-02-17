using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using TaskMaster.DataAccess.Context;
using TaskMaster.DataAccess.Interfaces;
using TaskMaster.Domain.Entities;

namespace TaskMaster.DataAccess.Repositories
{
    public class ProjectRepository(ApplicationDbContext dbContext) : IProjectRepository
    {
        private readonly ApplicationDbContext _dbContext = dbContext;
       
        public async Task<IEnumerable<Project>> GetAllAsync()
        {
            return await _dbContext.Projects
                .Include(p => p.Owner)
                .ToListAsync();
        }
        public async Task<Project?> GetByIdAsync(int id)
        { 
            return await _dbContext.Projects
                .Include(p => p.Owner)
                .FirstOrDefaultAsync(p => p.ProjectId == id);
        }
        public async Task AddAsync(Project project)
        {
            await _dbContext.Projects.AddAsync(project);
        }
        public  void Update(Project project)
        { 
             _dbContext.Projects.Update(project);
        }
        public void Delete(Project project)
        {
            _dbContext.Projects.Remove(project);
        }
        public async Task SaveChangesAsync()
        {
            await _dbContext.SaveChangesAsync();
        }
    }
}
