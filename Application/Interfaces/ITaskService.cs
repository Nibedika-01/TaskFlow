using TaskFlow.Application.DTOs;
using TaskFlow.Domain.Enums;

namespace TaskFlow.Application.Interfaces;

public interface ITaskService
{
    Task<IEnumerable<TaskDto>> GetAllTasksAsync(Domain.Enums.TaskStatus? status = null, Priority? priority= null);
    Task<TaskDto?> GetTaskByIdAsync(int id);
    Task<TaskDto> AddTaskAsync(CreateTaskDto createDto);
    Task<TaskDto> UpdateTaskAsync(int id, Domain.Enums.TaskStatus status);
    Task<bool> DeleteTaskAsync(int id);
}