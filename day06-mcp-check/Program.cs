using Microsoft.Extensions.AI;
using ModelContextProtocol.Client;

// Connect to your MCP server over HTTP
await using McpClient client = await McpClient.CreateAsync(
    new HttpClientTransport(new HttpClientTransportOptions
    {
        Endpoint = new Uri("http://localhost:5100/mcp"),
        Name = "TaskServer"
    }));

// 1. Discover: what tools does the server offer?
IList<McpClientTool> tools = await client.ListToolsAsync();
Console.WriteLine($"Server offers {tools.Count} tools:");
foreach (var tool in tools)
    Console.WriteLine($"  - {tool.Name}: {tool.Description}");

// 2. Call tools directly: no model involved
var overdue = tools.First(t => t.Name == "get_overdue_tasks");
Console.WriteLine($"\nget_overdue_tasks →\n{await overdue.InvokeAsync()}");

var byOwner = tools.First(t => t.Name == "get_tasks_by_owner");
Console.WriteLine($"\nget_tasks_by_owner(Priya) →\n{await byOwner.InvokeAsync(new AIFunctionArguments { ["owner"] = "Priya" })}");