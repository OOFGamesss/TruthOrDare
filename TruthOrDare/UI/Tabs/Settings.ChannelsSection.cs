using System;
using System.Collections.Generic;
using Dalamud.Interface.Utility.Raii;
using PluginUI.Components;
using PluginUI.Fonts;
using PluginUI.Layout;
using PluginUI.Theme;
using TruthOrDare.Models;

namespace TruthOrDare.UI.Tabs;

/// <summary>Draws the chat channel settings.</summary>

public sealed partial class SettingsTab
{
    private const int TriggerColumnCount = 3;
    private const float TriggerStackWidth = 480f;

    private static readonly ChatChannelType[] ChannelMenuOrder = BuildChannelMenuOrder();

    public void DrawChannelsSection()
    {
        using (var columns = UiColumns.Begin("channels", [1f, 1f]))
        {
            DrawOutputChannels();
            columns.Next();
            DrawPosting();
            DrawPerWinnerChannels();
        }

        DrawTriggerChannels();
    }

    private void DrawOutputChannels()
    {
        using var card = UiCard.Begin("output", CardStyle.Panel, "Where Messages Go", "Select an output channel for each message type.", stretch: true);
        if (!card.Success)
            return;

        var channels = Settings.ChatChannels;

        using var list = UiList.Begin();
        DrawChannel("rules", "Rules", channels.RulesChannel,
            value => channels.RulesChannel = value,
            "The rules block posted as a round opens.");

        DrawChannel("countdown", "Countdown", channels.CountdownChannel,
            value => channels.CountdownChannel = value,
            "The opening countdown, the entry warning, and the closing countdown.");

        DrawChannel("status", "Status", channels.StatusChannel,
            value => channels.StatusChannel = value,
            "Rolls closed, and the notice when too few players rolled.");

        DrawChannel("results", "Results", channels.ResultsChannel,
            value => channels.ResultsChannel = value,
            "Who was picked.");

        DrawChannel("prompts", "Prompts", channels.PromptChannel,
            value => channels.PromptChannel = value,
            "Truths and dares drawn from your list.");

        DrawChannel("jackpot", "Jackpot", channels.JackpotChannel,
            value => channels.JackpotChannel = value);

        DrawChannel("bonus", "Bonus prizes", channels.BonusPrizesChannel,
            value => channels.BonusPrizesChannel = value);
    }

    private void DrawPosting()
    {
        using var card = UiCard.Begin("posting", CardStyle.Panel, "Posting", "Control which events get announced.");
        if (!card.Success)
            return;

        using var columns = UiColumns.Begin("postingColumns", [1f, 1f], FieldStackWidth);
        DrawToggle("rules", "Announce the rules", Settings.AutoPostRules,
            value => Settings.AutoPostRules = value,
            "The rules block posted as a round opens. When off, nothing is posted before entry.");

        DrawToggle("opening", "Opening countdown", Settings.AutoPostCountdown,
            value => Settings.AutoPostCountdown = value,
            "Posts 3, 2, 1, Go before entry opens. When off, rolls are read the moment the round starts.");

        columns.Next();
        DrawToggle("closing", "Closing countdown", Settings.AutoPostClosingCountdown,
            value => Settings.AutoPostClosingCountdown = value,
            "Posts 3, 2, 1 as the entry window runs out.");

        DrawToggle("result", "Announce the result", Settings.AutoPostResults,
            value => Settings.AutoPostResults = value,
            "When off, use the Copy Outcome Message button on the Round page instead.");
    }

    private void DrawPerWinnerChannels()
    {
        using var card = UiCard.Begin("perPick", CardStyle.Panel, "Per-Pick Channels", stretch: true);
        if (!card.Success)
            return;

        var channels = Settings.ChatChannels;

        DrawToggle("separately", "Announce each pick separately", channels.UseWinnerSpecificChannels,
            value => channels.UseWinnerSpecificChannels = value,
            "Sends one message per picked player instead of a single summary line, so each can go to a different channel.");

        using var disabled = ImRaii.Disabled(!channels.UseWinnerSpecificChannels);
        using var columns = UiColumns.Begin("pickChannels", [1f, 1f], FieldStackWidth);
        DrawChannel("first", "First pick", channels.Winner1Channel, value => channels.Winner1Channel = value);
        columns.Next();
        DrawChannel("second", "Second pick", channels.Winner2Channel, value => channels.Winner2Channel = value);
    }

    private void DrawChannel(string id, string label, ChatChannelType current, Action<ChatChannelType> apply, string tooltip = "")
    {
        var currentLabel = ChatChannelSettings.GetChannelLabel(current);

        using var combo = UiCombo.Begin(id, label, currentLabel, ComboStyle.Row, tooltip);
        if (!combo.Success)
            return;

        foreach (var channel in ChannelMenuOrder)
        {
            var name = ChatChannelSettings.GetChannelLabel(channel);
            if (!combo.Option(name, channel == current))
                continue;

            apply(channel);
            config.Save();
        }
    }

    private static ChatChannelType[] BuildChannelMenuOrder()
    {
        var order = new List<ChatChannelType>();
        foreach (var channel in Enum.GetValues<ChatChannelType>())
        {
            if (channel == ChatChannelType.Alliance)
                continue;

            order.Add(channel);

            if (channel == ChatChannelType.Party)
                order.Add(ChatChannelType.Alliance);
        }

        return order.ToArray();
    }

    private void DrawTriggerChannels()
    {
        using var card = UiCard.Begin("triggers", CardStyle.Panel, "Where Triggers Are Read From");
        if (!card.Success)
            return;

        var prefix = Settings.TriggerPrefix;
        UiText.Draw(
            $"The plugin only acts on {prefix}tod, {prefix}join, {prefix}truth and {prefix}dare " +
            "in the channels ticked here.");

        using (ImRaii.Disabled(!Settings.EnableChatTriggers))
            DrawTriggerChecklist();

        if (!Settings.EnableChatTriggers)
            UiText.Draw("Chat triggers are switched off under Settings, Game.", Tone.Muted, TextSize.Small);
    }

    private void DrawTriggerChecklist()
    {
        var channels = Enum.GetValues<ChatChannelType>();
        var perColumn = (channels.Length + TriggerColumnCount - 1) / TriggerColumnCount;

        using var columns = UiColumns.Begin("triggerChannels", [1f, 1f, 1f], TriggerStackWidth);
        for (var i = 0; i < channels.Length; i++)
        {
            var startsColumn = i > 0 && i % perColumn == 0;
            if (startsColumn)
                columns.Next();

            DrawTriggerChannel(channels[i]);
        }
    }

    private void DrawTriggerChannel(ChatChannelType channel)
    {
        var selection = Settings.ChatChannels.TriggerChannels;
        var isTicked = selection.Contains(channel);
        var label = ChatChannelSettings.GetChannelLabel(channel);
        if (!UiCheckbox.Draw($"{channel}", label, ref isTicked))
            return;

        if (isTicked)
            selection.Add(channel);
        else
            selection.Remove(channel);

        config.Save();
    }
}
