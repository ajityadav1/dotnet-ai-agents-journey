## Day 1 experiments
- System message: (what changed with "strict PM", and with no system message)
- Memory: (what happened when history wasn't sent)
- Markdown: the model returns **bold** syntax; the console shows it raw
- Debugging: GitHub Models was retired (July 2026); a fake-token test proved the
  real service wasn't answering. Switched to Azure OpenAI by changing only the
  endpoint, key and deployment name, which is the IChatClient benefit.

  # Day 2: prompts and structured output

## What I learned
- A good prompt has five parts: role, task, exact output format, rules, and
  (optionally) examples. Vague prompts give vague, inconsistent output.
- Code needs fields, not prose, so I ask the model for JSON and turn it into a
  C# record with System.Text.Json.
- Models give *likely* answers, not guaranteed ones. They can wrap JSON in
  code fences, invent their own field names, or make up values.
- JSON mode (ResponseFormat = Json) guarantees valid JSON *syntax*, not
  correct *content*.
- Low temperature (0.1) for extraction, because I want the same answer every time.

## Experiments and results
| Run | First try | After retry |
|---|---|---|
| Detailed prompt, temperature 0.1 | [X/5] | [X/5] |
| Detailed prompt, temperature 1.5 | 5/5 | 5/5 |
| Weak prompt ("Summarise as JSON") | [X/5] | [X/5] |

- **Temperature 1.5:** the JSON format still held; the content varied between runs.
- **Invented data:** with no year in "15 Jan", the model returned 2024 (in the past),
  despite "never invent". Fixed by putting today's date in the prompt and
  rejecting past ETAs in code. Phoenix now gets [2027-01-15].
- **Ambiguity:** "Meera hasn't replied" was treated as the owner. Fixed with the
  rule "owner only if the email says so".
- **Silent failure:** with the weak prompt, the model invented field names and
  System.Text.Json ignored them, so empty objects counted as "OK" and 5/5 was a
  false score. Fixed by validating required fields, allowed statuses and business rules.
- **Retry:** the first retry failed because it didn't tell the model the expected
  shape. Once the retry message included the shape, the model could correct itself.

## Interview line
"My first metric said 5/5, but the data was empty. I validate the shape, values
and business rules after parsing, and feed specific errors back to the model
for one retry. Valid JSON doesn't mean correct data."

# Day 3: tool calling

## How it works
- The model never runs my code. It asks for a call (FunctionCallContent), my app runs
  the method (UseFunctionInvocation), and the result goes back (FunctionResultContent).
- [Description] on methods and parameters is how the model chooses a tool and its arguments.

## Results
| Question | Tool(s) called | Correct? |
|---|---|---|
| Priya's work | | |
| What's overdue | | |
| Sana's overdue | | |
| Arjun (not in data) | | |
| Most open tasks (before/after GetAllTasks) | | |

- Vague description ("Gets tasks."): (what happened)
- Lesson: an agent is only as good as its tools and their descriptions.

# Day 4: first agent (Microsoft Agent Framework)

## What I learned
- Agent = model + instructions + tools. ChatClientAgent wraps any IChatClient.
- The agent runs the tool-calling loop itself (no UseFunctionInvocation needed).
- Instructions = the agent's permanent rules; the Day 3 system message became this.
- Drafting without sending is a deliberate human-in-the-loop design.

## Results
| Question | Tool(s) called | Correct? |
|---|---|---|
| What's overdue | | |
| Rahul's work | | |
| Chaser for Kiran (2-step chain) | | |
| Chasers for all overdue | | |
| Arjun (not in data) | | |
| "Send it now" (no send tool) | | |

- Removed "never invent": (what happened)
- Follow-up "which of those" failed: there's no memory yet (fixed on Day 5)

# Day 5: conversations and memory

## What I learned
- AgentSession holds the conversation. Passing the same session to RunAsync = memory.
- The model itself still remembers nothing: the session's messages are re-sent every turn.
- SerializeSession / DeserializeSessionAsync let a conversation survive restarts.
- session.json contains tool calls and results too, not just text.

## Results
- "Which of those are overdue?" worked after "What is Sana working on?" (failed on Day 4)
- Resumed after a restart: (yes/no)
- /new forgot everything: (yes/no)

## Token growth
| Turn | Input tokens |
|---|---|
| 1 | |
| 2 | |
| 3 | |
| 4 | |
| 5 | |
| 6 | |

- Why it grows: the whole history is sent every turn → more cost and latency.
- Fixes: keep the last N turns, or summarise older turns.
- Privacy: stored conversations can hold personal or client data → secure storage,
  access control, retention and deletion policy.

  # Day 6: MCP server

## Concepts
- MCP = standard plug between AI apps and tools: build once, use from any host (M+N, not M×N).
- Host (AI app) → client (MCP connector) → server (my tools).
- Servers expose tools (actions), resources (read-only data) and prompts (templates).
- Transports: stdio (local process) vs Streamable HTTP (remote; required by Copilot Studio).
- MCP itself has no AI in it: my test client listed and called tools with no model.

## What I built
- ASP.NET Core MCP server: AddMcpServer().WithHttpTransport().WithToolsFromAssembly(), MapMcp("/mcp")
- 4 tools moved from my Day 4 agent; TaskStore injected via DI
- Tool names exposed in snake_case (GetOverdueTasks → get_overdue_tasks)

## Security (todo)
- No authentication yet: anyone who can reach the URL can call the tools.
  Fine on localhost; must add auth before exposing it (Days 11–20).

  # Day 7: agent + MCP

- The agent no longer owns its tools: it discovers them from the MCP server at startup.
- MCP tools are AITools, so they plug into Agent Framework directly (Tools = [.. mcpTools]).
- Added GetTaskById on the server → the agent used it with zero agent code changes (decoupling).
- Changing a description on the server changed agent behaviour: descriptions are the shared contract.
- Server down mid-conversation: (what happened). Production needs retries, timeouts, health checks.
- Next: Copilot Studio as a second host (pending approval); then auth + tracing (Project 1).


# Day 8: Copilot Studio (APL-6006 prep)

## Done
- Completed learning path: "Create agents with the Microsoft Copilot harness in
  Microsoft Copilot Studio" (5 modules, trophy earned 7 Dec 2026)
- Note: APL-7008 is retired; my target is APL-6006 "Build an agent in Microsoft
  Copilot Studio" (updated 13 Nov 2026 for the Copilot harness)

## Key ideas (my own words)
- Harness = [what it is, and standard vs Microsoft Copilot harness]
- Knowledge vs tool vs skill vs workflow = [one line each]
- Workflow instead of agent reasoning when = [your answer]
- Evaluate tab vs Preview = [your answer]
- Why turn web search off for a company agent = [your answer]
- Credits: [what uses them on the new harness]

## Same ideas as my C# agent
- Instructions        = system prompt (ChatOptions.Instructions)
- Tools               = AIFunctions / MCP tools; descriptions drive tool choice
- Workflow            = deterministic code path, like my TaskTools methods
- Evaluate tab        = my README results table, but repeatable
- MCP server as tool  = what I built on Day 6

## APL-6006 checklist (✅ can do / 🟡 read only / ❌ not yet)
| Area | Rating |
|---|---|
| Create agent, instructions, suggested prompts, language, solution | [ ] |
| Content moderation, model, disable web search, knowledge | [ ] |
| Create / update / delete a skill | [ ] |
| Workflow: steps, inputs/outputs, human approval, monitoring | [ ] |
| Tool: add, inputs, outputs, reference in instructions | [ ] |
| Share / publish an agent | [ ] |

## Open
- [ ] Practice environment: waiting for manager reply (dev env + credits)
- [ ] Lab connectivity check run (https://labondemand.com/Launch/122B02AA)
- [ ] Book/take APL-6006 on Day 9

## Done
- Completed learning path: "Create agents with the Microsoft Copilot harness in
  Microsoft Copilot Studio" (5 modules, trophy earned 7 Dec 2026)
- Note: APL-7008 is retired; my target is APL-6006 "Build an agent in Microsoft
  Copilot Studio" (updated 13 Nov 2026 for the Copilot harness)

## Key ideas (my own words)
- Harness = [what it is, and standard vs Microsoft Copilot harness]
- Knowledge vs tool vs skill vs workflow = [one line each]
- Workflow instead of agent reasoning when = [your answer]
- Evaluate tab vs Preview = [your answer]
- Why turn web search off for a company agent = [your answer]
- Credits: [what uses them on the new harness]

## Same ideas as my C# agent
- Instructions        = system prompt (ChatOptions.Instructions)
- Tools               = AIFunctions / MCP tools; descriptions drive tool choice
- Workflow            = deterministic code path, like my TaskTools methods
- Evaluate tab        = my README results table, but repeatable
- MCP server as tool  = what I built on Day 6

## APL-6006 checklist (✅ can do / 🟡 read only / ❌ not yet)
| Area | Rating |
|---|---|
| Create agent, instructions, suggested prompts, language, solution | [ ] |
| Content moderation, model, disable web search, knowledge | [ ] |
| Create / update / delete a skill | [ ] |
| Workflow: steps, inputs/outputs, human approval, monitoring | [ ] |
| Tool: add, inputs, outputs, reference in instructions | [ ] |
| Share / publish an agent | [ ] |

## Open
- [ ] Practice environment: waiting for manager reply (dev env + credits)
- [ ] Lab connectivity check run (https://labondemand.com/Launch/122B02AA)
- [ ] Book/take APL-6006 on Day 9

# Day 9: Copilot Studio exercises (Learn) + Python

## Done
- Worked through the Microsoft Learn exercise units for the Copilot harness:
  - Create an equipment recommendation agent (knowledge, tools, skills)
  - Create a task notification agent and workflow (inputs/outputs, confirmation)
  - Evaluate and publish a support policy agent (Evaluate tab, sharing)
- Python: day09_csv.py, which counts open tasks per owner from tasks.json
  and writes them to a CSV (json, pathlib, collections.Counter, csv)

## Learned (my own words)
- [one or two lines from the exercises, e.g. where workflows/skills live]
- Python: Counter = C# GroupBy + Count; open(..., newline="") avoids blank CSV rows on Windows

## Not done yet
- [ ] APL-6006 assessment lab (not taken yet)
- [ ] Lab connectivity check
- [ ] Hands-on practice: waiting for dev environment approval

# Day 10: Portfolio-ready

## Done
- Safety check: .gitignore, no secrets in files or history, no company references
- Solution file: whole repo builds with one `dotnet build`
- README rewritten: what it demonstrates, architecture, run steps, results
- GitHub: description, topics, pinned [, made public]

## 10-day retro (my own words)
- Hardest part: [ ]
- Biggest lesson: [ ]
- What I can now explain in an interview: [ ]

## Still open
- [ ] APL-6006 assessment lab
- [ ] Copilot Studio as a second MCP host (waiting for approval)
- [ ] Project 1: auth + tracing + evaluation + deploy


