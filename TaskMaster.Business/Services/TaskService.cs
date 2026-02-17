using Microsoft.EntityFrameworkCore;
using TaskMaster.Business.Interfaces;
using TaskMaster.Common.Common;
using TaskMaster.Contracts.Tasks;
using TaskMaster.DataAccess.Interfaces;
using TaskMaster.Domain.Entities;
using TaskMaster.Domain.Enums;
using TaskMaster.Domain.Exceptions;

namespace TaskMaster.Business.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _taskRepository;
        private readonly ICurrentUserService _currentUserService;

        public TaskService(
            ITaskRepository taskRepository,
            ICurrentUserService currentUserService)
        {
            _taskRepository = taskRepository;
            _currentUserService = currentUserService;
        }

        public async Task<PagedResult<TaskResponseDto>> GetAllAsync(int pageNumber, int pageSize)
        { 
            const int maxPageSize = 50;

            pageNumber = pageNumber <= 0 ? 1 : pageNumber;
            pageSize = pageSize <= 0 ? 10 : pageSize;
            pageSize = pageSize > maxPageSize ? maxPageSize : pageSize;


            var query = _taskRepository.GetQueryable().AsNoTracking();
                

            var totalCount = await query.CountAsync();

            var tasks = await query
                .OrderByDescending(t => t.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var mapped = tasks.Select(task => new TaskResponseDto
            {
                Id = task.TaskId,
                Title = task.Title,
                Description = task.Description,
                Priority = task.Priority,
                Status = task.Status,
                DueDate = task.DueDate,
                ProjectId = task.ProjectId,
                CreatedByUserId = task.CreatedByUserId,
                CreatedByName = task.CreatedByUser == null
                    ? string.Empty
                    : $"{task.CreatedByUser.FirstName} {task.CreatedByUser.LastName}"
            });

            return new PagedResult<TaskResponseDto>
            {
                Items = mapped,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<TaskResponseDto> GetTaskByIdAsync(int id)
        {
            var task = await _taskRepository.GetByIdAsync(id);

            if (task == null)
                throw new NotFoundException("Task not found.");

            return new TaskResponseDto
            {
                Id = task.TaskId,
                Title = task.Title,
                Description = task.Description,
                Priority = task.Priority,
                Status = task.Status,
                DueDate = task.DueDate,
                ProjectId = task.ProjectId,
                CreatedByUserId = task.CreatedByUserId,
                CreatedByName = task.CreatedByUser == null
                    ? string.Empty
                    : $"{task.CreatedByUser.FirstName} {task.CreatedByUser.LastName}"
            };
        }

        public async Task<TaskResponseDto> CreateTaskAsync(CreateTaskDto createTaskDto)
        {
            var task = new TaskItem
            {
                Title = createTaskDto.Title,
                Description = createTaskDto.Description,
                Priority = createTaskDto.Priority,
                DueDate = createTaskDto.DueDate,
                ProjectId = createTaskDto.ProjectId,
                AssignedToUserId = createTaskDto.AssignedToUserId,
                CreatedByUserId = _currentUserService.UserId,
                Status = TaskItemStatus.IN_PROGRESS // safer to set default explicitly
            };

            await _taskRepository.AddAsync(task);
            await _taskRepository.SaveChangesAsync();

            return new TaskResponseDto
            {
                Id = task.TaskId,
                Title = task.Title,
                Description = task.Description,
                Priority = task.Priority,
                Status = task.Status,
                DueDate = task.DueDate,
                ProjectId = task.ProjectId,
                CreatedByUserId = task.CreatedByUserId,
                CreatedByName = string.Empty
            };
        }

        public async Task<bool> UpdateTaskAsync(int id, UpdateTaskDto dto)
        {
            var task = await _taskRepository.GetByIdAsync(id);

            if (task == null)
                throw new NotFoundException("Task not found.");

            if (task.CreatedByUserId != _currentUserService.UserId
                && _currentUserService.Role != UserRole.ADMIN)
            {
                throw new UnauthorizedException("You are not allowed to update this task.");
            }

            task.Title = dto.Title;
            task.Description = dto.Description;
            task.Priority = dto.Priority;
            task.Status = dto.Status;
            task.DueDate = dto.DueDate;
            task.AssignedToUserId = dto.AssignedToUserId;

            _taskRepository.Update(task);
            await _taskRepository.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteTaskAsync(int id)
        {
            var task = await _taskRepository.GetByIdAsync(id);

            if (task == null)
                throw new NotFoundException("Task not found.");

            if (task.CreatedByUserId != _currentUserService.UserId
                && _currentUserService.Role != UserRole.ADMIN)
            {
                throw new UnauthorizedException("You are not allowed to delete this task.");
            }

            task.IsDeleted = true;

            _taskRepository.Update(task);
            await _taskRepository.SaveChangesAsync();

            return true;
        }
    }
}
