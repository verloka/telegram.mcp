using Microsoft.Extensions.Configuration;

namespace TelegramChannelBot;

// Strongly-typed bot config. Keys resolved in priority order: CLI arg, appsettings.json, env var.
public sealed class BotConfig
{
    public required string BotToken { get; init; }
    public required string ChannelId { get; init; }

    private static readonly string[] TokenKeys = ["token", "BotToken", "TELEGRAM_BOT_TOKEN"];
    private static readonly string[] ChannelKeys = ["channel", "ChannelId", "TELEGRAM_CHANNEL_ID"];

    public static BotConfig Load(IConfiguration cfg)
    {
        var token = First(cfg, TokenKeys);
        var channel = First(cfg, ChannelKeys);

        if (string.IsNullOrWhiteSpace(token))
            throw new InvalidOperationException(
                "Bot token is missing. Set TELEGRAM_BOT_TOKEN, or pass --token=<token>.");
        if (string.IsNullOrWhiteSpace(channel))
            throw new InvalidOperationException(
                "Channel id is missing. Set TELEGRAM_CHANNEL_ID, or pass --channel=@name|-100....");

        return new BotConfig
        {
            BotToken = token.Trim(),
            ChannelId = channel.Trim(),
        };
    }

    private static string? First(IConfiguration cfg, params string[] keys)
    {
        foreach (var key in keys)
        {
            var value = cfg[key];
            if (!string.IsNullOrWhiteSpace(value))
                return value;
        }
        return null;
    }
}
