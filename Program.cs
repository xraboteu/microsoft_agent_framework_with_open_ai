using Microsoft.Agents.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace AgentFrameworkSample;

class Program
{
    static async Task Main(string[] args)
    {
        var builder = Host.CreateApplicationBuilder(args);

        builder.Configuration
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

        builder.Services.Configure<OpenAiOptions>(
            builder.Configuration.GetSection("OpenAI"));

        builder.Services.AddHttpClient<OpenAiLlmClient>();
        builder.Services.AddSingleton<ILlmClient, OpenAiLlmClient>();
        builder.Services.AddSingleton<AIAgent, MyBusinessAgent>();

        var host = builder.Build();

        var agent = host.Services.GetRequiredService<AIAgent>();

        var question = "Qu'est-ce que l'architecture Clean Architecture en .NET ?";
        Console.WriteLine($"Question : {question}\n");

        var response = await agent.RunAsync(question, cancellationToken: CancellationToken.None);

        Console.WriteLine($"Réponse : {response.Text}");
    }
}

