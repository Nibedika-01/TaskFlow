using Microsoft.Extensions.DependencyInjection;
using TaskFlow.Application.Interfaces;
using TaskFlow.Application.Services;
using TaskFlow.Domain.Interfaces;
using TaskFlow.Infrastructure.Repositories;
using TaskFlow.Presentation.Commands;

var provider = new ServiceCollection()
    .AddSingleton<ITaskRepository, JsonTaskRepository>()
    .AddSingleton<ITaskService, TaskService>()
    .BuildServiceProvider ();

var svc = provider.GetRequiredService<ITaskService>();
if(args.Length == 0) { HelpCommand.Print(); return; }

try
{
    await (args[0].ToLower() switch
    {
        "add" => AddCommand.RunAsyc(args, svc),
        "list" => ListCommand.RunAsync(args, svc),
        "update" => UpdateCommand.RunAsync(args, svc),
        "delete" => DeleteCommand.RunAsync(args, svc),
        _ => Task.Run(() => HelpCommand.Print())
    });
} catch( ArgumentException ex)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"Error: {ex.Message}");
    Console.ResetColor();
}