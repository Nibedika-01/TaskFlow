namespace TaskFlow.Domain.Entities;


public class TaskItem
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public string? Description { get; set; }
    public Enums.TaskStatus Status { get; set; } = Enums.TaskStatus.Todo;
    public Enums.Priority Priority { get; set; } = Enums.Priority.Medium;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? DueDate { get; set; }
    public bool IsOverDue => 
        DueDate.HasValue && DueDate.Value < DateTime.UtcNow && Status != Enums.TaskStatus.Done;
}