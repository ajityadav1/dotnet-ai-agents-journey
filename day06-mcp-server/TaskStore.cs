using System.Text.Json;

public class TaskStore
{
    public List<TaskItem> Tasks { get; }
    public DateOnly Today => DateOnly.FromDateTime(DateTime.Today);

    public TaskStore(string path) =>
        Tasks = JsonSerializer.Deserialize<List<TaskItem>>(File.ReadAllText(path),
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
}

public record TaskItem(int Id, string Title, string Owner, string Status, DateOnly DueDate);