# .NET AI Agents Journey

A hands-on learning repo: building AI agents in **C#** with **Microsoft Agent Framework**,
**Model Context Protocol (MCP)** and **Azure OpenAI (Microsoft Foundry)**, with a small
Python track alongside. All data is dummy data.

## What this demonstrates
- Calling an LLM through `IChatClient` (Microsoft.Extensions.AI), provider-agnostic
- Structured output with validation and a retry loop (syntax → shape → values → rules)
- Tool calling: the model decides, C# executes
- An agent with instructions, tools, and persisted conversation memory
- An **MCP server** in ASP.NET Core (Streamable HTTP) and an agent that **discovers its tools
  at runtime**, so new tools need no agent code change
- Failure handling when the tool server goes down

## Architecture
```mermaid
flowchart LR
    U[User] --> A[C# agent<br/>Microsoft Agent Framework]
    A -->|chat + tool decisions| M[Azure OpenAI<br/>Microsoft Foundry]
    A -->|MCP over Streamable HTTP| S[MCP server<br/>ASP.NET Core]
    C[Copilot Studio agent<br/>planned] -.->|MCP over HTTP| S
    S --> D[(tasks.json<br/>dummy data)]
```

## Tech stack
C# / .NET · Microsoft.Extensions.AI · Microsoft Agent Framework · ModelContextProtocol C# SDK ·
ASP.NET Core · Azure OpenAI · Python 3 (json, dataclasses, csv)

## Run it
Prerequisites: .NET SDK [version], an Azure OpenAI deployment.

```bash
# 1. secrets (stored outside the repo via user-secrets)
cd day07-agent-mcp
dotnet user-secrets set "AzureOpenAI:Endpoint"   "https://<your-resource>.openai.azure.com/openai/v1/"
dotnet user-secrets set "AzureOpenAI:Key"        "<your-key>"
dotnet user-secrets set "AzureOpenAI:Deployment" "<your-deployment-name>"

# 2. start the MCP server
cd ../day06-mcp-server
dotnet run --urls http://localhost:5100

# 3. in a second terminal, start the agent
cd ../day07-agent-mcp
dotnet run
```

## Results (manual test, Day 7)
| Question | Result |
|---|---|
| What's overdue? | [✅/❌] |
| Tasks for one owner | [✅/❌] |
| Draft a chaser (2 tool calls) | [✅/❌] |
| Follow-up using memory | [✅/❌] |
| Unknown person, no invention | [✅/❌] |
| MCP server stopped mid-chat | [what happened] |

## Progress
| Day | Topic | Folder |
|---|---|---|
| 1 | Streaming chat with IChatClient | day01-chat |
| 2 | Structured output, validation, retry | day02-structured |
| 3 | Tool calling | day03-tools |
| 4 | Agent with Agent Framework | day04-agent |
| 5 | Sessions, memory, persistence | day05-memory |
| 6 | MCP server + test client | day06-mcp-server, day06-mcp-check |
| 7 | Agent using MCP tools | day07-agent-mcp |
| 8–9 | Copilot Studio (Copilot harness) learning path | NOTES.md |
| 10 | Repo clean-up and docs | — |

## What I'd build next
- Authentication on the MCP server (API key → Entra ID / OAuth)
- Tracing with OpenTelemetry / Application Insights
- An evaluation set with accuracy numbers instead of manual checks
- Deploy the MCP server to Azure Container Apps
- Connect a Copilot Studio agent to the same MCP server