using TaskMaster.Common.Common;
using TaskMaster.Contracts.Tasks;

namespace TaskMaster.Business.Interfaces
{
    public interface ITaskService
    {
        Task<PagedResult<TaskResponseDto>> GetAllAsync(int pageNumber, int pageSize);
        Task<TaskResponseDto> GetTaskByIdAsync(int id);
        Task<TaskResponseDto> CreateTaskAsync(CreateTaskDto createTaskDto);
        Task<bool> UpdateTaskAsync(int id, UpdateTaskDto dto);
        Task<bool> DeleteTaskAsync(int id);
    }
}
