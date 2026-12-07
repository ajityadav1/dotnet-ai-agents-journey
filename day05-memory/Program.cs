using System.ClientModel;
using System.ComponentModel;
using System.Text.Json;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using OpenAI;

var config = new ConfigurationBuilder().AddUserSecrets<Program>().Build();

// Plain IChatClient, as on Day 1. No UseFunctionInvocation: the agent adds it.
IChatClient chatClient = new OpenAIClient(
        new ApiKeyCredential(config["AzureOpenAI:Key"]!),
        new OpenAIClientOptions { Endpoint = new Uri(config["AzureOpenAI:Endpoint"]!) })
    .GetChatClient(config["AzureOpenAI:Deployment"]!)
    .AsIChatClient();

var tasks = JsonSerializer.Deserialize<List<TaskItem>>(
    File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "tasks.json")),
    new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;

var tools = new TaskTools(tasks, DateOnly.FromDateTime(DateTime.Today));

// The agent = model + instructions + tools, in one object
AIAgent agent = new ChatClientAgent(chatClient, new ChatClientAgentOptions
{
    Name = "PMAssistant",
    ChatOptions = new ChatOptions
    {
        Instructions = $"""
            You are a project management assistant. Today is {DateTime.Today:yyyy-MM-dd}.
            - Answer ONLY from tool results. Never invent tasks, people or dates.
            - If a person or task isn't in the data, say so clearly.
            - You can DRAFT chaser messages, but you never send anything.
            - Be concise. Plain text only.
            """,
        Tools =
        [
            AIFunctionFactory.Create(tools.GetTasksByOwner),
            AIFunctionFactory.Create(tools.GetOverdueTasks),
            AIFunctionFactory.Create(tools.GetAllTasks),
            AIFunctionFactory.Create(tools.DraftChaserMessage)
        ]
    }
});

// ---- Memory: one session for the whole conversation, saved to disk ----
string sessionPath = Path.Combine(AppContext.BaseDirectory, "session.json");
AgentSession session;

if (File.Exists(sessionPath))
{
    using var doc = JsonDocument.Parse(File.ReadAllText(sessionPath));
    session = await agent.DeserializeSessionAsync(doc.RootElement.Clone());
    Console.WriteLine("Resumed your previous conversation. Type /new to start fresh.");
}
else
{
    session = await agent.CreateSessionAsync();
    Console.WriteLine("New conversation.");
}

int turn = 0;
while (true)
{
    Console.Write("\nYou: ");
    string? input = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(input)) break;

    if (input.Trim() == "/new")
    {
        session = await agent.CreateSessionAsync();
        File.Delete(sessionPath);
        Console.WriteLine("Started a new conversation.");
        continue;
    }

    AgentResponse response = await agent.RunAsync(input, session);   // same session every turn
    turn++;
    Console.WriteLine($"{agent.Name}: {response.Text}");
    Console.WriteLine($"  [turn {turn}] tokens in/out: {response.Usage?.InputTokenCount}/{response.Usage?.OutputTokenCount}");

    // Save after every turn, so a crash or restart loses nothing
    JsonElement saved = await agent.SerializeSessionAsync(session);
    File.WriteAllText(sessionPath, saved.GetRawText());
}

// ---- Tools: the same as Day 3, plus a chaser draft ----
class TaskTools(List<TaskItem> tasks, DateOnly today)
{
    [Description("Gets all tasks owned by one person. Use when the user asks about a specific person's tasks.")]
    public List<TaskItem> GetTasksByOwner([Description("The owner's first name, for example Priya")] string owner)
    {
        Console.WriteLine($"  [tool called] GetTasksByOwner(\"{owner}\")");
        return tasks.Where(t => t.Owner.Equals(owner, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    [Description("Gets all tasks that are past their due date and not yet done.")]
    public List<TaskItem> GetOverdueTasks()
    {
        Console.WriteLine("  [tool called] GetOverdueTasks()");
        return tasks.Where(t => t.Status != "Done" && t.DueDate < today).ToList();
    }

    [Description("Gets every task, for questions that compare people or need the full list.")]
    public List<TaskItem> GetAllTasks()
    {
        Console.WriteLine("  [tool called] GetAllTasks()");
        return tasks;
    }

    [Description("Drafts a polite follow-up message to a task's owner. It only drafts; it never sends anything.")]
    public string DraftChaserMessage([Description("The task's id number")] int taskId)
    {
        Console.WriteLine($"  [tool called] DraftChaserMessage({taskId})");
        var t = tasks.FirstOrDefault(x => x.Id == taskId);
        if (t is null) return $"No task with id {taskId}.";

        int daysLate = today.DayNumber - t.DueDate.DayNumber;
        string timing = daysLate > 0 ? $"{daysLate} day(s) overdue" : $"due {t.DueDate:dd MMM}";
        return $"DRAFT (not sent) to {t.Owner}: Hi {t.Owner}, a quick check on \"{t.Title}\" ({timing}). " +
               "Could you share the current status and a new ETA? Thanks!";
    }
}

record TaskItem(int Id, string Title, string Owner, string Status, DateOnly DueDate);