// dotnet add package Microsoft.Extensions.AI --prerelease
// dotnet add package Microsoft.Extensions.AI.Ollama --prerelease
// dotnet add package Microsoft.Extensions.Hosting
// dotnet add package Microsoft.Extensions.DependencyInjection

using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Text;

var builder = Host.CreateApplicationBuilder(args);

// ⚙️ Configura o Ollama local com o modelo llama3.1:latest
builder.Services.AddKeyedSingleton<IChatClient>("ollama",
    new OllamaChatClient(new Uri("http://localhost:11434/"), "llama3.1:latest"));

var app = builder.Build();
var chat = app.Services.GetRequiredKeyedService<IChatClient>("ollama");

// 💬 Mensagem de sistema
var messages = new List<ChatMessage>
{
    new(ChatRole.System,
        "Você é um comediante brasileiro. " +
        "Responda sempre em português do Brasil, de forma divertida, criativa e muito objetiva.")
};

Console.WriteLine("🎭 llama3.1:latest — Comediante Brasileiro");
Console.WriteLine("Digite sua pergunta (ou /sair):");

while (true)
{
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.Write("> ");
    Console.ResetColor();

    var input = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(input)) continue;
    if (input.Equals("/sair", StringComparison.OrdinalIgnoreCase)) break;

    messages.Add(new ChatMessage(ChatRole.User, input));

    Console.ForegroundColor = ConsoleColor.Green;

    // 🌀 Stream de resposta (token a token)
    var sb = new StringBuilder();

    await foreach (var update in chat.GetStreamingResponseAsync(messages))
    {
        if (update?.Text is { Length: > 0 })
        {
            Console.Write(update.Text);
            sb.Append(update.Text);
        }
    }

    Console.WriteLine();
    Console.ResetColor();

    // ✅ Adiciona a resposta completa ao histórico para manter o contexto
    var respostaFinal = sb.ToString().Trim();
    messages.Add(new ChatMessage(ChatRole.Assistant, respostaFinal));
}

Console.WriteLine("Até a próxima! 🎤");
