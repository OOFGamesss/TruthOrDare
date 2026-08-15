using System;
using Dalamud.Game.Chat;
using Dalamud.Game.Text;
using Dalamud.Game.Text.SeStringHandling;
using Dalamud.Plugin.Services;
using TruthOrDare.Config;
using TruthOrDare.Services;
using TruthOrDare.Utility;

namespace TruthOrDare.Events;

/// <summary>Listens for chat messages for rolls and triggers, then hands them to the round service.</summary>

public sealed class ChatListener : IDisposable
{
    private readonly IChatGui chatGui;
    private readonly Configuration config;
    private readonly RoundService rounds;
    private readonly IPluginLog log;

    private bool listening;

    public ChatListener(IChatGui chatGui, Configuration config, RoundService rounds, IPluginLog log)
    {
        this.chatGui = chatGui;
        this.config = config;
        this.rounds = rounds;
        this.log = log;
    }

    public void Enable()
    {
        if (listening)
            return;

        chatGui.ChatMessage += OnChatMessage;
        listening = true;
        log.Debug("Chat listener started, the plugin window is open");
    }

    public void Disable()
    {
        if (!listening)
            return;

        chatGui.ChatMessage -= OnChatMessage;
        listening = false;
        log.Debug("Chat listener stopped, the plugin window is closed");
    }

    private void OnChatMessage(IHandleableChatMessage message)
    {
        var text = message.Message.TextValue;
        if (string.IsNullOrWhiteSpace(text))
            return;

        if (message.LogKind == XivChatType.RandomNumber)
        {
            HandleRoll(message);
            return;
        }

        if (IsDiceChannel(message.LogKind) && RollParser.LooksLikeRoll(message.Message) && HandleRoll(message))
            return;

        HandleTrigger(message.LogKind, message.Sender, text);
    }

    private static bool IsDiceChannel(XivChatType type) =>
        type is XivChatType.Party or XivChatType.CrossParty or XivChatType.Alliance;

    private bool HandleRoll(IHandleableChatMessage message)
    {
        var settings = config.Settings;

        var roll = RollParser.Parse(
            message.LogKind, message.Message, message.Sender,
            settings.EnableRandomDetection, settings.EnableDiceDetection);

        if (roll is not { } parsed)
            return false;

        rounds.RecordRoll(parsed.PlayerName, parsed.Value, parsed.Max);
        return true;
    }

    private void HandleTrigger(XivChatType type, SeString sender, string text)
    {
        var settings = config.Settings;
        var senderText = sender.TextValue;

        if (TriggerParser.Parse(text, settings.TriggerPrefix) is not { } trigger)
            return;

        if (!settings.EnableChatTriggers)
        {
            log.Information($"Ignored a {trigger} trigger from {senderText}, chat triggers are turned off");
            return;
        }

        if (ChatTypeMap.ToChannelType(type) is not { } channel)
        {
            log.Information($"Ignored a {trigger} trigger from {senderText}, {type} is not a channel the plugin reads");
            return;
        }

        if (!settings.ChatChannels.TriggerChannels.Contains(channel))
        {
            log.Information($"Ignored a {trigger} trigger from {senderText}, {channel} is not a ticked trigger channel");
            return;
        }

        var player = PlayerNameNormaliser.FromLink(sender) ?? PlayerNameNormaliser.Normalise(senderText);
        log.Information($"Accepted a {trigger} trigger in {channel} from \"{senderText}\", read as \"{player}\"");

        rounds.HandleTrigger(trigger, player);
    }

    public void Dispose() => Disable();
}
