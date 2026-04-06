using System.Text.Json;
using TaskFlow.Domain.Entities;
using System.Text.Json.Serialization;
using TaskFlow.Domain.Interfaces;

namespace TaskFlow.Infrastructure.Repositories;

public class JsonTaskRepository : ITaskRepository
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _opts = new()
    {
        WriteIndented = true, //this makes the json file more human readable
        Converters = { new JsonStringEnumConverter() } //converts enums to their string representation in json
    };

    public JsonTaskRepository(string filePath = "tasks.json")
        => _filePath = filePath;

    private async Task<List<TaskItem>> LoadAsync()
    {
        if (!File.Exists(_filePath)) return []; //if file with filepath doesnt exist return empty list
        var json = await File.ReadAllTextAsync(_filePath); //reads the file asynchronuously
        if(string.IsNullOrWhiteSpace(json)) return []; //handles empty files
        return JsonSerializer.Deserialize<List<TaskItem>>(json, _opts) ?? []; //deserializes the json into a list of TaskItem, if deserialization fails return empty list
    }

    private async Task SaveAsync(List<TaskItem> tasks)
    {
        await File.WriteAllTextAsync(_filePath,
            JsonSerializer.Serialize(tasks, _opts)); //serializes the list of TaskItem into json and writes it to the file asynchronously
    }

    public async Task<IEnumerable<TaskItem>> GetAllAsync() 
        => await LoadAsync();
    public async Task<TaskItem?> GetByIdAsync(int id)
        => (await LoadAsync()).FirstOrDefault(t => t.Id == id);

    public async Task<TaskItem> AddAsync(TaskItem task)
    {
        var tasks = await LoadAsync();
        task.Id = tasks.Count > 0 ? tasks.Max(t => t.Id) + 1 : 1; //assigns a new id to the task, if there are existing tasks it takes the max id and adds 1, otherwise it starts at 1
        tasks.Add(task); //adds the new task to the list
        await SaveAsync(tasks);
        return task;
    }

    public async Task<TaskItem> UpdateAsync(TaskItem task)
    {
        var tasks = await LoadAsync();
        var i = tasks.FindIndex(t => t.Id == task.Id);
        if (i == -1) throw new KeyNotFoundException($"Task with id {task.Id} not found"); //if task with the given id is not found tjrow exception
        tasks[i] = task;
        await SaveAsync(tasks);
        return task;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var tasks = await LoadAsync();
        var task = tasks.FirstOrDefault(t => t.Id == id);
        if (task == null) return false; //if task with the given id is not found return false
        tasks.Remove(task); //removes the task from the list
        await SaveAsync(tasks);
        return true;
    }
}