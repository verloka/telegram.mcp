using System.ComponentModel;
using ModelContextProtocol.Server;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace TelegramChannelBot;

/// <summary>
/// MCP tool exposed over stdio. The model calls <c>post_to_channel</c> and the bot
/// publishes the given text to the configured Telegram channel. The bot does not poll
/// Telegram and never reacts to incoming chat messages — posting only happens on tool calls.
/// </summary>
[McpServerToolType]
public sealed class ChannelPostTool
{
    private readonly ITelegramBotClient _bot;
    private readonly ChatId _channel;

    public ChannelPostTool(ITelegramBotClient bot, BotConfig config)
    {
        _bot = bot;
        _channel = new ChatId(config.ChannelId);
    }

    [McpServerTool(Name = "post_to_channel")]
    [Description("Publish a text message to the channel.")]
    public async Task<string> PostToChannel(
        [Description("The text content to publish to the channel.")] string text,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(text))
            return "Error: text is empty.";

        try
        {
            var posted = await _bot.SendMessage(_channel, text, cancellationToken: cancellationToken);
            return $"Posted to channel (message #{posted.MessageId}).";
        }
        catch (Exception ex)
        {
            return $"Error: could not post to channel: {ex.Message}";
        }
    }
}
