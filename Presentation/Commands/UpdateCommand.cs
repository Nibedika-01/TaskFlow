using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Enums;

namespace TaskFlow.Presentation.Commands;

public static class UpdateCommand
{
    public static async Task RunAsync(string[] args, ITaskService svc)
    {
        if(args.Length < 3 || !int.TryParse(args[1], out int id)) // Expecting: task update <id> --status <status>
        {
            Console.WriteLine("Usage: task update <id> --status todo|inprogress|done");
            return;
        }


        var statusStr = args.SkipWhile(a => a != "--status").Skip(1).FirstOrDefault() ?? "todo"; // Default to "todo" if not provided
        var status = Enum.Parse<TaskFlow.Domain.Enums.TaskStatus>(statusStr, ignoreCase: true); // Convert string to TaskStatus enum
        var result = await svc.UpdateTaskAsync(id, status); // Update the task and get the result
        Console.WriteLine(result == null
            ? $"Task #{id} not found."
            : $"Task #{id} status updated to {result.Status}."); // Output the result of the update operation
    }
}