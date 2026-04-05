using TaskFlow.Domain.Enums;

namespace TaskFlow.Application.DTOs;

public class TaskDto
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public Domain.Enums.TaskStatus Status { get; set; }
    public Priority Priority { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? DueDate { get; set; }
    public bool IsOverDue { get; set; }

}