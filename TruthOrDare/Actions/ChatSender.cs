using System;
using Dalamud.Plugin.Services;
using ECommons.Automation;

namespace TruthOrDare.Actions;

/// <summary>Sends a chat line to the game</summary>

public sealed class ChatSender
{
    private readonly IChatGui chatGui;
    private readonly IPluginLog log;

    public ChatSender(IChatGui chatGui, IPluginLog log)
    {
        this.chatGui = chatGui;
        this.log = log;
    }

    public void Send(string message)
    {
        if (string.IsNullOrWhiteSpace(message))
            return;

        try
        {
            log.Information($"Chat out: {message}");
            Chat.SendMessage(message);
        }
        catch (Exception ex)
        {
            log.Error(ex, $"Failed to post to chat: {message}");
            chatGui.PrintError($"[ToD] Could not post to chat: {ex.Message}");
        }
    }
}
