using TaskFlow.Application.Interfaces;

namespace TaskFlow.Presentation.Commands;

public static class DeleteCommand
{
    public static async Task RunAsync(string[] args, ITaskService svc)
    {
        if (args.Length < 2 || !int.TryParse(args[1], out var id))
        {
            Console.WriteLine("Usage: task delete <id>");
            return;
        }

        Console.Write($"Delete task #{id}? (y/n): ");
        if (Console.ReadLine()?.Trim().ToLower() != "y")
        { Console.WriteLine("Cancelled."); return; }
        var deleted = await svc.DeleteTaskAsync(id);
        Console.WriteLine(deleted ? $"Task #{id} deleted." : $"Task #{id} not found.");
    }
}

