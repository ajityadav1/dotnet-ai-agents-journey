using System.ClientModel;
using System.ComponentModel;
using System.Text.Json;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using OpenAI;

var config = new ConfigurationBuilder().AddUserSecrets<Program>().Build();

// Same Azure client as Day 1, plus .UseFunctionInvocation() so tool calls run automatically
IChatClient chatClient = new ChatClientBuilder(
        new OpenAIClient(
                new ApiKeyCredential(config["AzureOpenAI:Key"]!),
                new OpenAIClientOptions { Endpoint = new Uri(config["AzureOpenAI:Endpoint"]!) })
            .GetChatClient(config["AzureOpenAI:Deployment"]!)
            .AsIChatClient())
    .UseFunctionInvocation()
    .Build();

// Load the dummy task data
var tasks = JsonSerializer.Deserialize<List<TaskItem>>(
    File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "tasks.json")),
    new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;

var tools = new TaskTools(tasks, DateOnly.FromDateTime(DateTime.Today));

// Register the C# methods as tools the model may call
var chatOptions = new ChatOptions
{
    Tools =
    [
        AIFunctionFactory.Create(tools.GetTasksByOwner),
        AIFunctionFactory.Create(tools.GetOverdueTasks)
    ]
};

List<ChatMessage> history =
[
    new(ChatRole.System, $"""
        You are a project assistant. Today is {DateTime.Today:yyyy-MM-dd}.
        Answer ONLY from tool results. If the data doesn't contain the answer, say so.
        Never invent tasks or people. Plain text only.
        """)
];

while (true)
{
    Console.Write("\nYou: ");
    string? input = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(input)) break;
    history.Add(new(ChatRole.User, input));

    ChatResponse response = await chatClient.GetResponseAsync(history, chatOptions);
    Console.WriteLine($"AI: {response.Text}");
    history.AddMessages(response);   // keeps tool calls + results in history too
}

// ---- The tools: ordinary C# methods with descriptions ----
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
}

record TaskItem(int Id, string Title, string Owner, string Status, DateOnly DueDate);