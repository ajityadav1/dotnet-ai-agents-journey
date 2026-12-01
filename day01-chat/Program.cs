using System.ClientModel;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using OpenAI;

var config = new ConfigurationBuilder().AddUserSecrets<Program>().Build();

string endpoint = config["AzureOpenAI:Endpoint"] ?? throw new InvalidOperationException("Missing secret: AzureOpenAI:Endpoint");
string key = config["AzureOpenAI:Key"] ?? throw new InvalidOperationException("Missing secret: AzureOpenAI:Key");
string deployment = config["AzureOpenAI:Deployment"] ?? throw new InvalidOperationException("Missing secret: AzureOpenAI:Deployment");

// Point the OpenAI client at your Azure OpenAI resource
IChatClient chatClient = new OpenAIClient(
        new ApiKeyCredential(key),
        new OpenAIClientOptions { Endpoint = new Uri(endpoint) })
    .GetChatClient(deployment)   // Azure uses the DEPLOYMENT name, e.g. "gpt-4o"
    .AsIChatClient();

List<ChatMessage> history =
    new List<ChatMessage> { new(ChatRole.System, "You are a project status assistant. Answer in three bullet points.") };

while (true)
{
    Console.Write("You: ");
    string? input = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(input)) break;   // empty line = exit
    history.Add(new(ChatRole.User, input));

    Console.Write("AI: ");
    string reply = "";
    await foreach (ChatResponseUpdate update in chatClient.GetStreamingResponseAsync(history))
    {
        Console.Write(update.Text);   // prints words as they arrive
        reply += update.Text;
    }
    Console.WriteLine();
    history.Add(new(ChatRole.Assistant, reply));   // remember the reply for the next turn
}