using System.ComponentModel;
using ModelContextProtocol.Server;

[McpServerToolType]
public class TaskTools(TaskStore store)
{
    [McpServerTool, Description("Gets all tasks owned by one person. Use when the user asks about a specific person's tasks.")]
    public List<TaskItem> GetTasksByOwner([Description("The owner's first name, for example Priya")] string owner)
    {
        Console.WriteLine($"[MCP tool] GetTasksByOwner(\"{owner}\")");
        return store.Tasks.Where(t => t.Owner.Equals(owner, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    [McpServerTool, Description("Gets all tasks that are past their due date and not yet done.")]
    public List<TaskItem> GetOverdueTasks()
    {
        Console.WriteLine("[MCP tool] GetOverdueTasks()");
        return store.Tasks.Where(t => t.Status != "Done" && t.DueDate < store.Today).ToList();
    }

    [McpServerTool, Description("Gets every task, for questions that compare people or need the full list.")]
    public List<TaskItem> GetAllTasks()
    {
        Console.WriteLine("[MCP tool] GetAllTasks()");
        return store.Tasks;
    }

    [McpServerTool, Description("Drafts a polite follow-up message to a task's owner. It only drafts; it never sends anything.")]
    public string DraftChaserMessage([Description("The task's id number")] int taskId)
    {
        Console.WriteLine($"[MCP tool] DraftChaserMessage({taskId})");
        var t = store.Tasks.FirstOrDefault(x => x.Id == taskId);
        if (t is null) return $"No task with id {taskId}.";

        int daysLate = store.Today.DayNumber - t.DueDate.DayNumber;
        string timing = daysLate > 0 ? $"{daysLate} day(s) overdue" : $"due {t.DueDate:dd MMM}";
        return $"DRAFT (not sent) to {t.Owner}: Hi {t.Owner}, a quick check on \"{t.Title}\" ({timing}). " +
               "Could you share the current status and a new ETA? Thanks!";
    }
}