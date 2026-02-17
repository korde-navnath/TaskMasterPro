using TaskMaster.Business.Interfaces;
using TaskMaster.Contracts.Project;
using TaskMaster.DataAccess.Interfaces;
using TaskMaster.Domain.Entities;
using TaskMaster.Domain.Exceptions;

namespace TaskMaster.Business.Services
{
    public class ProjectService : IProjectService
    {
        private readonly IProjectRepository _projectRepository;

        public ProjectService(IProjectRepository projectRepository)
        {
            _projectRepository = projectRepository;
        }

        public async Task<IEnumerable<ProjectResponseDto>> GetAllAsync()
        {
            try
            {
                var projects = await _projectRepository.GetAllAsync();

                return projects.Select(p => new ProjectResponseDto
                {
                    ProjectId = p.ProjectId,
                    ProjectName = p.ProjectName,
                    Description = p.Description,
                    OwnerId = p.OwnerId,
                    OwnerName = p.Owner.FirstName + " " + p.Owner.LastName,
                    StartDate = p.StartDate,
                    EndDate = p.EndDate,
                    IsActive = p.IsActive
                });
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while retrieving projects.", ex);
            }
        }

        public async Task<ProjectResponseDto> GetByIdAsync(int id)
        {
            try
            {
                var project = await _projectRepository.GetByIdAsync(id);

                if (project == null)
                    throw new NotFoundException($"Project with ID {id} not found.");

                return new ProjectResponseDto
                {
                    ProjectId = project.ProjectId,
                    ProjectName = project.ProjectName,
                    Description = project.Description,
                    OwnerId = project.OwnerId,
                    OwnerName = project.Owner.FirstName + " " + project.Owner.LastName,
                    StartDate = project.StartDate,
                    EndDate = project.EndDate,
                    IsActive = project.IsActive
                };
            }
            catch (NotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while retrieving the project.", ex);
            }
        }

        public async Task<ProjectResponseDto> CreateAsync(CreateProjectDto dto)
        {
            try
            {
                if (dto.EndDate < dto.StartDate)
                    throw new BadRequestException("End date cannot be before start date.");

                var project = new Project
                {
                    ProjectName = dto.ProjectName,
                    Description = dto.Description,
                    OwnerId = dto.OwnerId,
                    StartDate = dto.StartDate,
                    EndDate = dto.EndDate,
                    IsActive = true
                };

                await _projectRepository.AddAsync(project);
                await _projectRepository.SaveChangesAsync();

                return new ProjectResponseDto
                {
                    ProjectId = project.ProjectId,
                    ProjectName = project.ProjectName,
                    Description = project.Description,
                    OwnerId = project.OwnerId,
                    OwnerName = "",
                    StartDate = project.StartDate,
                    EndDate = project.EndDate,
                    IsActive = project.IsActive
                };
            }
            catch (BadRequestException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while creating the project.", ex);
            }
        }

        public async Task<bool> UpdateAsync(int id, UpdateProjectDto dto)
        {
            var project = await _projectRepository.GetByIdAsync(id);

            if (project == null)
                throw new NotFoundException($"Project with ID {id} not found.");

            if (dto.EndDate < dto.StartDate)
                throw new BadRequestException("End date cannot be before start date.");

            project.ProjectName = dto.ProjectName;
            project.Description = dto.Description;
            project.StartDate = dto.StartDate;
            project.EndDate = dto.EndDate;
            project.IsActive = dto.IsActive;

            _projectRepository.Update(project);
            await _projectRepository.SaveChangesAsync();

            return true;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var project = await _projectRepository.GetByIdAsync(id);

            if (project == null)
                throw new NotFoundException($"Project with ID {id} not found.");

            _projectRepository.Delete(project);
            await _projectRepository.SaveChangesAsync();

            return true;
        }

    }
}
