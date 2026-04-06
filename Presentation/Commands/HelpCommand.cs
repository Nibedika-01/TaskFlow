namespace TaskFlow.Presentation.Commands;

public static class HelpCommand
{
    public static void Print()
    {
        Console.WriteLine("\nTaskFlow CLI");
        Console.WriteLine("  task add \"Title\" [--priority low|medium|high] [--due yyyy-MM-dd]");
        Console.WriteLine("  task list");
        Console.WriteLine("  task update <id> --status todo|inprogress|done");
        Console.WriteLine("  task delete <id>");
    }
}