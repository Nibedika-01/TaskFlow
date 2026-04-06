using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Enums;

namespace TaskFlow.Presentation.Commands;

public static class ListCommand
{
    public static async Task RunAsync(string[] args, ITaskService svc)
    {
        var tasks = (await svc.GetAllTasksAsync()).ToList(); //gets all tasks from the service and converts it to a list for easier manipulation

        if (!tasks.Any()) { Console.WriteLine("No tasks found."); return; } //if there are no tasks, print message and return

        Console.WriteLine($"\n{"ID",-4} {"Title",-30} {"Status",-12} {"Priority",-10} {"Due",-12} {"Overdue"}"); //table header with column names, using string interpolation and alignment for better formatting
        Console.WriteLine(new string('-', 78));

        foreach (var t in tasks)
        {
            Console.ForegroundColor = t.IsOverDue ? ConsoleColor.Red
                                    : t.Status == Domain.Enums.TaskStatus.Done ? ConsoleColor.Green
                                    : ConsoleColor.White; //sets the console text color based on the task's status, overdue tasks are red, completed tasks are green, and others are white

            var due = t.DueDate?.ToString("yyyy-MM-dd") ?? "-"; //formats the due date as a string, if there is no due date it shows a dash
            var overdue = t.IsOverDue ? "YES" : ""; //if the task is overdue, it shows "YES" in the overdue column, otherwise it is empty
            Console.WriteLine($"{t.Id,-4} {t.Title,-30} {t.Status,-12} {t.Priority,-10} {due,-12} {overdue}"); //prints the task information in a formatted way, using string interpolation and alignment for better formatting
        }
        Console.ResetColor();
        Console.WriteLine();
    }
}