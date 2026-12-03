using System.ClientModel;
using System.Text.Json;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using OpenAI;

var config = new ConfigurationBuilder().AddUserSecrets<Program>().Build();
IChatClient chatClient = new OpenAIClient(
        new ApiKeyCredential(config["AzureOpenAI:Key"]!),
        new OpenAIClientOptions { Endpoint = new Uri(config["AzureOpenAI:Endpoint"]!) })
    .GetChatClient(config["AzureOpenAI:Deployment"]!)
    .AsIChatClient();

// Five made-up, messy status emails (dummy data only)
string[] emails =
[
    "Hi team, Phoenix is slipping. Priya says the vendor API is late, new go-live 15 Jan. Risk: budget overrun.",
    "Atlas update from Rahul: all good, on schedule, nothing to flag.",
    "Quick one - Orion testing found 40 bugs. Not sure about dates yet. Sana owns it. Worried about QA capacity.",
    "Re: Nova. We're behind by two weeks. Revised ETA 2027-02-10. Owner: Kiran. Risks: data migration, licences.",
    "Zephyr is fine I think? Meera hasn't replied. Maybe a small delay."
];

// ---- Experiment switch: true = weak prompt, false = detailed prompt ----
bool useWeakPrompt = false;

DateOnly today = DateOnly.FromDateTime(DateTime.Today);

const string expectedShape = """
    {"project": string, "owner": string or null, "status": "OnTrack" | "AtRisk" | "Delayed",
     "newEta": "yyyy-MM-dd" or null, "risks": [string]}
    """;

string systemPrompt = useWeakPrompt
    ? "Summarise this email as JSON."
    : $"""
      You extract project status from emails. Today's date is {today:yyyy-MM-dd}.
      Return ONLY a JSON object in exactly this shape:
      {expectedShape}
      Rules:
      - Never invent information. If something isn't in the email, use null or an empty list.
      - "owner" is only a person the email says owns the project; otherwise null.
      - If a date has no year, use its next occurrence after today.
      """;

var jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
var chatOptions = new ChatOptions { Temperature = 0.1f, ResponseFormat = ChatResponseFormat.Json };

int firstTrySuccess = 0, finalSuccess = 0;

foreach (string email in emails)
{
    List<ChatMessage> messages = [new(ChatRole.System, systemPrompt), new(ChatRole.User, email)];

    for (int attempt = 1; attempt <= 2; attempt++)
    {
        ChatResponse response = await chatClient.GetResponseAsync(messages, chatOptions);
        string raw = response.Text.Trim().Replace("```json", "").Replace("```", "").Trim();

        StatusUpdate? update = null;
        string? error;
        try
        {
            update = JsonSerializer.Deserialize<StatusUpdate>(raw, jsonOptions);
            error = Validate(update, today);
        }
        catch (JsonException ex)
        {
            error = $"invalid JSON: {ex.Message}";
        }

        if (error is null)
        {
            Console.WriteLine($"OK (attempt {attempt}): {update!.Project} | Owner: {update.Owner ?? "-"} | {update.Status} | " +
                              $"ETA: {update.NewEta?.ToString("yyyy-MM-dd") ?? "-"} | Risks: {string.Join(", ", update.Risks ?? [])}");
            if (attempt == 1) firstTrySuccess++;
            finalSuccess++;
            break;
        }

        Console.WriteLine($"REJECTED (attempt {attempt}): {error}\n  RAW: {raw}");

        // Tell the model exactly what was wrong AND what shape we expect
        messages.Add(new(ChatRole.Assistant, raw));
        messages.Add(new(ChatRole.User,
            $"Your answer was rejected: {error}. Return ONLY a JSON object in exactly this shape: {expectedShape}"));
    }
}

Console.WriteLine($"\nPrompt: {(useWeakPrompt ? "WEAK" : "DETAILED")}");
Console.WriteLine($"First-try success: {firstTrySuccess}/{emails.Length}");
Console.WriteLine($"After retry:       {finalSuccess}/{emails.Length}");

// Checks the SHAPE and VALUES, not just whether the JSON parsed
static string? Validate(StatusUpdate? u, DateOnly today)
{
    string[] allowedStatuses = ["OnTrack", "AtRisk", "Delayed"];
    if (u is null) return "empty result";
    if (string.IsNullOrWhiteSpace(u.Project)) return "missing 'project'";
    if (!allowedStatuses.Contains(u.Status)) return $"'status' must be OnTrack, AtRisk or Delayed (got '{u.Status}')";
    if (u.NewEta is { } eta && eta < today) return $"'newEta' {eta:yyyy-MM-dd} is in the past";
    return null; // null = valid
}

record StatusUpdate(string Project, string? Owner, string Status, DateOnly? NewEta, string[] Risks);