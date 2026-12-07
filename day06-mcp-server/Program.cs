var builder = WebApplication.CreateBuilder(args);

// The task data, shared by all tool calls
builder.Services.AddSingleton(new TaskStore(Path.Combine(AppContext.BaseDirectory, "tasks.json")));

// Register the MCP server: HTTP transport + every [McpServerToolType] class in this project
builder.Services.AddMcpServer()
    .WithHttpTransport()
    .WithToolsFromAssembly();

var app = builder.Build();

app.MapGet("/health", () => "healthy");   // a normal endpoint, for checking the server is up
app.MapMcp("/mcp");                       // the MCP endpoint

app.Run();