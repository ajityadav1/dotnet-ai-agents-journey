using System.ClientModel;
using System.Text.Json;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using ModelContextProtocol.Client;
using OpenAI;

var config = new ConfigurationBuilder().AddUserSecrets<Program>().Build();

IChatClient chatClient = new OpenAIClient(
        new ApiKeyCredential(config["AzureOpenAI:Key"]!),
        new OpenAIClientOptions { Endpoint = new Uri(config["AzureOpenAI:Endpoint"]!) })
    .GetChatClient(config["AzureOpenAI:Deployment"]!)
    .AsIChatClient();

// ---- Connect to the MCP server and DISCOVER its tools ----
string mcpEndpoint = config["Mcp:Endpoint"] ?? "http://localhost:5100/mcp";
await using McpClient mcpClient = await McpClient.CreateAsync(
    new HttpClientTransport(new HttpClientTransportOptions
    {
        Endpoint = new Uri(mcpEndpoint),
        Name = "TaskServer"
    }));

IList<McpClientTool> mcpTools = await mcpClient.ListToolsAsync();
Console.WriteLine($"Connected to {mcpEndpoint}: {mcpTools.Count} tools ({string.Join(", ", mcpTools.Select(t => t.Name))})");

// ---- The same agent as Day 5, but its tools come from the server ----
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
        Tools = [.. mcpTools]   // MCP tools ARE AITools, so they plug straight in
    }
});

// ---- Memory, as on Day 5 ----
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
}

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

    try
    {
        AgentResponse response = await agent.RunAsync(input, session);
        Console.WriteLine($"{agent.Name}: {response.Text}");
        var serializedSession = await agent.SerializeSessionAsync(session);
        File.WriteAllText(sessionPath, serializedSession.GetRawText());
    }
    catch (Exception ex)   // e.g. the MCP server went down
    {
        Console.WriteLine($"[error] {ex.GetType().Name}: {ex.Message}");
    }
}