# Telegram Channel Bot (MCP)

An [MCP](https://modelcontextprotocol.io) server (stdio transport) that publishes messages
to a Telegram channel. A model (LLM) calls the `post_to_channel` tool and the bot posts
that text to the channel.

The bot **does not poll Telegram and never reacts to incoming chat messages** — publishing
happens only when the tool is called over stdio.

> Replaces the previous Threads MCP server.

## Tool

| Tool              | Argument | Description                            |
| ----------------- | -------- | -------------------------------------- |
| `post_to_channel` | `text`   | Publish text to the configured channel |

## Setup

1. Create a bot with [@BotFather](https://t.me/BotFather) and copy its **token**.
2. Add the bot to your channel as an **administrator** with "Post messages" permission.
3. Get the **channel id**:
   - Public channel: use `@your_channel`.
   - Private channel: use the numeric id, e.g. `-1001234567890`.

## Configuration

Provide the token and channel id by any of these (highest priority first):

| Setting    | Command-line arg | Environment variable  | appsettings.json |
| ---------- | ---------------- | --------------------- | ---------------- |
| Bot token  | `--token=...`    | `TELEGRAM_BOT_TOKEN`  | `BotToken`       |
| Channel id | `--channel=...`  | `TELEGRAM_CHANNEL_ID` | `ChannelId`      |

## Use as an MCP server

Register it with your MCP client. Example (`mcp.json`):

```json
{
  "mcpServers": {
    "telegram-channel": {
      "command": "dotnet",
      "args": ["run", "--project", "y:/telegram.mcp/TelegramChannelBot"],
      "env": {
        "TELEGRAM_BOT_TOKEN": "123456:ABC...",
        "TELEGRAM_CHANNEL_ID": "@my_channel"
      }
    }
  }
}
```

Or run a published build directly:

```json
{
  "mcpServers": {
    "telegram-channel": {
      "command": "TelegramChannelBot.exe",
      "env": {
        "TELEGRAM_BOT_TOKEN": "123456:ABC...",
        "TELEGRAM_CHANNEL_ID": "@my_channel"
      }
    }
  }
}
```

The bot must be an **administrator** of the channel with posting rights.
For a private channel use the numeric id (e.g. `-1001234567890`).
