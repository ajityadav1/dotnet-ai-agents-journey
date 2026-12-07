# .NET AI Agents Journey

Learning to build AI agents in C# with Microsoft Agent Framework, MCP and Azure OpenAI
(Microsoft Foundry). Dummy data only.

## Architecture (Day 7)

```mermaid
flowchart LR
    U[User] --> A[C# agent<br/>Microsoft Agent Framework]
    A -->|chat + tool decisions| M[Azure OpenAI gpt-4o<br/>Microsoft Foundry]
    A -->|MCP over Streamable HTTP| S[MCP server<br/>ASP.NET Core]
    C[Copilot Studio agent<br/>pending approval] -.->|MCP over HTTP| S
    S --> D[(tasks.json<br/>dummy data)]
```

The agent discovers its tools from the MCP server at startup, so new tools added
to the server are available to every host without changing agent code.

## Progress
| Day | Topic | Folder |
|---|---|---|
| 1 | Streaming chat with IChatClient | day01-chat |
| 2 | Structured output, validation, retry | day02-structured |
| 3 | Tool calling | day03-tools |
| 4 | Agent with Agent Framework | day04-agent |
| 5 | Sessions, memory, persistence | day05-memory |
| 6 | MCP server + no-AI test client | day06-mcp-server, day06-mcp-check |
| 7 | Agent using MCP tools | day07-agent-mcp |

## Run it
1. `cd day06-mcp-server` → `dotnet run --urls http://localhost:5100`
2. Set user secrets for Azure OpenAI (endpoint, key, deployment)
3. `cd day07-agent-mcp` → `dotnet run`

## Results
| Question | Correct? |
|---|---|
| What's overdue? | [ ] |
| Rahul's tasks | [ ] |
| Chaser for Kiran's overdue task (2-step) | [ ] |
| Follow-up "which of those" (memory) | [ ] |
| Unknown person (no invention) | [ ] |

## What I'd add next
- Authentication on the MCP server (API key, then OAuth)
- Tracing with Application Insights / OpenTelemetry
- An evaluation set with accuracy numbers