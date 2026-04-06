using TaskFlow.Application.DTOs;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Enums;

namespace TaskFlow.Presentation.Commands;

public static class AddCommand
{
    public static async Task RunAsyc(string[] args, ITaskService svc)
    {
        if(args.Length < 2)
        {
            Console.WriteLine("Usage: task add \"Title\" [--priority low|medium|high] [--due yyyy-MM-dd]");
            return;
        }

        var priorityStr = ParseFlag(args, "--priority") ?? "medium";
        var dueDateStr = ParseFlag(args, "--due");

        var dto = new CreateTaskDto
        {
            Title = args[1],
            Priority = Enum.Parse<Priority>(priorityStr, ignoreCase: true),
            DueDate = dueDateStr != null ? DateTime.Parse(dueDateStr) : null
        };

        var result = await svc.AddTaskAsync(dto);
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"Created task with ID {result.Id}: {result.Title}");
        Console.ResetColor();
    }

    private static string? ParseFlag(string[] args, string flag)
    {
        var index = Array.IndexOf(args, flag);
        if (index != -1 && index + 1 < args.Length)
        {
            return args[index + 1];
        }
        return null;
    }
}