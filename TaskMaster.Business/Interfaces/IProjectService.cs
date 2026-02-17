using TaskMaster.Contracts.Project;

namespace TaskMaster.Business.Interfaces
{
    public interface IProjectService
    {
            Task<IEnumerable<ProjectResponseDto>> GetAllAsync();
            Task<ProjectResponseDto?> GetByIdAsync(int id);
            Task<ProjectResponseDto> CreateAsync(CreateProjectDto dto);
            Task<bool> UpdateAsync(int id, UpdateProjectDto dto);
            Task<bool> DeleteAsync(int id);
    }
}
