using System.Net.NetworkInformation;
using TaskFlow.Application.DTOs;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Enums;
using TaskFlow.Domain.Interfaces;

namespace TaskFlow.Application.Services;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _taskRepository;
    public TaskService(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    public async Task<IEnumerable<TaskDto>> GetAllTasksAsync(
        Domain.Enums.TaskStatus? status = null, Priority? priority = null)
    {
        var tasks = await _taskRepository.GetAllAsync();
        return tasks
            .Where(t => status == null || t.Status == status)
            .Where(t => priority == null || t.Priority == priority)
            .OrderBy(t => t.IsOverDue ? 0 : 1)
            .ThenBy(t => t.DueDate ?? DateTime.MaxValue)
            .Select(ToDto); 
    }

    public async Task<TaskDto?> GetTaskByIdAsync(int id)
    {
        var task = await _taskRepository.GetByIdAsync(id);
        return task == null ? null: ToDto(task);
    }
    
    public async Task<TaskDto> AddTaskAsync(CreateTaskDto createDto)
    {
        if(string.IsNullOrWhiteSpace(createDto.Title))
            throw new ArgumentException("Title is required", nameof(createDto.Title));
        if(createDto.Title.Length > 200)
            throw new ArgumentException("Title cannot exceed 200 characters", nameof(createDto.Title));
        if(createDto.DueDate.HasValue && createDto.DueDate.Value.Date < DateTime.UtcNow)
            throw new ArgumentException("Due date cannot be in the past", nameof(createDto.DueDate));

        var entity = new TaskItem
        {
            Title = createDto.Title,
            Description = createDto.Description,
            Priority = createDto.Priority,
            DueDate = createDto.DueDate,
            Status = Domain.Enums.TaskStatus.Todo,
            CreatedAt = DateTime.UtcNow,
        };

        var saved = await _taskRepository.AddAsync(entity);
        return ToDto(saved);
    }

    public async Task<TaskDto> UpdateTaskAsync(int id, Domain.Enums.TaskStatus status)
    {
        var task = await _taskRepository.GetByIdAsync(id);
        if(task == null)
            throw new KeyNotFoundException($"Task with id {id} not found");
        task.Status = status;
        var updated = await _taskRepository.UpdateAsync(task);
        return ToDto(updated);
    }

    public async Task<bool> DeleteTaskAsync(int id)
    {
        var task = await _taskRepository.GetByIdAsync(id);
        if(task == null)
            throw new KeyNotFoundException($"Task with id {id} not found");
        return await _taskRepository.DeleteAsync(id);
    }

    private static TaskDto ToDto(TaskItem t) => new()
    {
        Id = t.Id,
        Title = t.Title,
        Description = t.Description,
        Status = t.Status,
        Priority = t.Priority,
        CreatedAt = t.CreatedAt,
        DueDate = t.DueDate,
        IsOverDue = t.IsOverDue
    };

}