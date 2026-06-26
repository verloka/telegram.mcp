using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Telegram.Bot;
using TelegramChannelBot;

var builder = Host.CreateApplicationBuilder(args);

// MCP stdio transport: stdout is reserved for the protocol. All logs go to stderr.
builder.Logging.AddConsole(options =>
{
    options.LogToStandardErrorThreshold = LogLevel.Trace;
});

var config = BotConfig.Load(builder.Configuration);

builder.Services.AddSingleton(config);
builder.Services.AddSingleton<ITelegramBotClient>(_ => new TelegramBotClient(config.BotToken));

builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly();

await builder.Build().RunAsync();
